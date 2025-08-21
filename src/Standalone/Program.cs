using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PoriginsServer.Data.Contexts;
using Domain.Common;
using Domain.Common.Helpers;
using Domain.World;
using Domain.World.Models.Spawns;
using PoriginsServer.Loaders.Groups;
using PoriginsServer.Loaders.Interfaces;
using PoriginsServer.Loaders.Items;
using PoriginsServer.Loaders.Monsters;
using PoriginsServer.Loaders.Quest;
using PoriginsServer.Loaders.Spawns;
using PoriginsServer.Loaders.Spells;
using PoriginsServer.Loaders.Vocations;
using PoriginsServer.Loaders.World;
using PoriginsServer.Networking.Listeners;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Scripts;
using PoriginsServer.Server.Common.Contracts.Tasks;
using PoriginsServer.Server.Compiler;
using PoriginsServer.Server.Configurations;
using PoriginsServer.Server.Events.Subscribers;
using PoriginsServer.Server.Helpers.Extensions;
using PoriginsServer.Server.Routines.Channels;
using PoriginsServer.Server.Routines.Creatures;
using PoriginsServer.Server.Routines.Items;
using PoriginsServer.Server.Routines.Persistence;
using PoriginsServer.Server.Routines.World;
using PoriginsServer.Server.Security;
using PoriginsServer.Server.Tasks;
using Serilog;
using Standalone.IoC;

namespace Standalone;

public class Program
{
    private static CancellationTokenSource _cancellationTokenSource;
    private static CancellationToken _cancellationToken;

    public static async Task Main()
    {
        Console.Title = "POrigins Server";

        var sw = new Stopwatch();
        sw.Start();

        _cancellationTokenSource = new CancellationTokenSource();
        _cancellationToken = _cancellationTokenSource.Token;

        var container = Container.BuildConfigurations();

        var (serverConfiguration, _, logConfiguration) = (container.Resolve<ServerConfiguration>(),
            container.Resolve<GameConfiguration>(), container.Resolve<LogConfiguration>());

        var (logger, _) = (container.Resolve<ILogger>(), container.Resolve<LoggerConfiguration>());

        logger.Information("Welcome to OpenCoreMMO Server!");

        logger.Information("Log set to: {Log}", logConfiguration.MinimumLevel);
        logger.Information("Environment: {Env}", Environment.GetEnvironmentVariable("ENVIRONMENT"));

        logger.Step("Building extensions...", "{files} extensions build",
            () => ExtensionsCompiler.Compile(serverConfiguration.Data, serverConfiguration.Extensions));

        container = Container.BuildAll();
        PoriginsServer.Server.Helpers.IoC.Initialize(container);
        
        // Initialize ServiceLocator for Domain layer
        Domain.Common.Contracts.Infrastructure.ServiceLocator.SetServiceProvider(container);
        Domain.Common.Contracts.Infrastructure.ServiceLocator.SetPokemonService(
            container.Resolve<Domain.Common.Contracts.Services.IPokemonService>());
        Domain.Common.Contracts.Infrastructure.ServiceLocator.SetDiscordService(
            container.Resolve<Domain.Common.Contracts.Services.IDiscordService>());
        Domain.Common.Contracts.Infrastructure.ServiceLocator.SetChatChannelService(
            container.Resolve<PoriginsServer.Game.Core.Domain.Common.Contracts.Services.IChatChannelService>());
        Domain.Common.Contracts.Infrastructure.ServiceLocator.SetMailBoxService(
            container.Resolve<PoriginsServer.Game.Core.Domain.Common.Contracts.Services.IMailBoxService>());
        Domain.Common.Contracts.Infrastructure.ServiceLocator.SetDepotService(
            container.Resolve<PoriginsServer.Game.Core.Domain.Common.Contracts.Services.IDepotService>());
        Domain.Common.Contracts.Infrastructure.ServiceLocator.SetStashService(
            container.Resolve<PoriginsServer.Game.Core.Domain.Common.Contracts.Services.IStashService>());

        GameAssemblyCache.Load();

        await LoadDatabase(container, logger, _cancellationToken);

        Rsa.LoadPem(serverConfiguration.Data);

        container.Resolve<IEnumerable<IRunBeforeLoaders>>().ToList().ForEach(x => x.Run());
        container.Resolve<FactoryEventSubscriber>().AttachEvents();

        container.Resolve<ItemTypeLoader>().Load();

        container.Resolve<QuestDataLoader>().Load();

        container.Resolve<WorldLoader>().Load();

        container.Resolve<SpawnLoader>().Load();

        container.Resolve<VocationLoader>().Load();
        container.Resolve<SpellLoader>().Load();

        container.Resolve<MonsterLoader>().Load();
        container.Resolve<GroupLoader>().Load();

        container.Resolve<IEnumerable<IStartupLoader>>().ToList().ForEach(x => x.Load());

        container.Resolve<IScriptManager>().Initialize();

        container.Resolve<SpawnManager>().StartSpawn();

        var scheduler = container.Resolve<IScheduler>();
        var dispatcher = container.Resolve<IDispatcher>();
        var persistenceDispatcher = container.Resolve<IPersistenceDispatcher>();

        dispatcher.Start(_cancellationToken);
        scheduler.Start(_cancellationToken);
        persistenceDispatcher.Start(_cancellationToken);

        scheduler.AddEvent(new SchedulerEvent(1000, container.Resolve<GameCreatureRoutine>().StartChecking));
        scheduler.AddEvent(new SchedulerEvent(1000, container.Resolve<GameItemRoutine>().StartChecking));
        scheduler.AddEvent(new SchedulerEvent(1000, container.Resolve<GameChatChannelRoutine>().StartChecking));
        scheduler.AddEvent(new SchedulerEvent(WorldLight.EVENT_WORLD_LIGHT_INTERVAL,
            container.Resolve<GameWorldRoutine>().StartChecking));

        container.Resolve<PlayerPersistenceRoutine>().Start(_cancellationToken);

        container.Resolve<EventSubscriber>().AttachEvents();
        container.Resolve<IEnumerable<IStartup>>().ToList().ForEach(x => x.Run());

        container.Resolve<IEventAggregator>().Initialize();

        StartListening(container, _cancellationToken);

        container.Resolve<IGameServer>().Open();

        sw.Stop();

        logger.Step("Running Garbage Collector", "Garbage collected", () =>
        {
            GC.Collect(2, GCCollectionMode.Aggressive);
            GC.WaitForPendingFinalizers();
        });

        logger.Information("Memory usage: {Mem} MB",
            Math.Round(Process.GetCurrentProcess().WorkingSet64 / 1024f / 1024f, 2));

        logger.Information("Server is {Up}! {Time} ms", "up", sw.ElapsedMilliseconds);

        SetupShutdownHandlers(logger, container);

        try
        {
            await Task.Delay(Timeout.Infinite, _cancellationToken);
        }
        catch (TaskCanceledException)
        {
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Unhandled exception occurred");
        }
        finally
        {
            await Shutdown(logger, container);
        }
    }

    private static void SetupShutdownHandlers(ILogger logger, IServiceProvider container)
    {
        Console.CancelKeyPress += (sender, eventArgs) =>
        {
            _cancellationTokenSource.Cancel();
            eventArgs.Cancel = true;
        };

        AppDomain.CurrentDomain.ProcessExit += (sender, eventArgs) =>
        {
            if (_cancellationTokenSource.IsCancellationRequested)
                return;

            Shutdown(logger, container).Wait();
            _cancellationTokenSource.Cancel();
        };
    }

    private static async Task Shutdown(ILogger logger, IServiceProvider container)
    {
        logger.Warning("Server is in Shutdown...");

        container.Resolve<IScriptManager>().GlobalEvents.ExecuteShutdown();
        await container.Resolve<PlayerPersistenceRoutine>().SavePlayers();

        container.Resolve<LoginListener>().Dispose();
        container.Resolve<GameListener>().Dispose();

        await container.Resolve<IDispatcher>().WaitForCompletionAsync();
        container.Resolve<IDispatcher>().Dispose();

        await container.Resolve<IPersistenceDispatcher>().WaitForCompletionAsync();
        container.Resolve<IPersistenceDispatcher>().Dispose();
    }

    private static async Task LoadDatabase(IServiceProvider container, ILogger logger,
        CancellationToken cancellationToken)
    {
        var (_, databaseName) = container.Resolve<DatabaseConfiguration>();
        var context = container.Resolve<NeoContext>();

        logger.Information("Loading database: {Db}", databaseName);

        try
        {
            await context.Database.EnsureCreatedAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Unable to connect to database");
            Environment.Exit(0);
        }

        logger.Information("{Db} database loaded", databaseName);


    }

    private static void StartListening(IServiceProvider container, CancellationToken cancellationToken)
    {
        container.Resolve<LoginListener>().BeginListening(cancellationToken);
        container.Resolve<GameListener>().BeginListening(cancellationToken);
    }
}