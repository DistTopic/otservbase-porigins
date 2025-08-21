using System;
using System.Linq;
using System.Reflection;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.World;
using Domain.Creatures;
using Domain.World;
using Domain.World.Map;
using PoriginsServer.Networking.Handlers;
using PoriginsServer.Scripts.LuaJIT.IoC.Modules;
using PoriginsServer.Server.Commands.Movements;
using PoriginsServer.Server.Commands.Player;
using PoriginsServer.Server.Commands.WaitingInLine;
using PoriginsServer.Server.Common.Contracts.Tasks;
using PoriginsServer.Server.Tasks;
using Standalone.IoC.Modules;
using PathFinder = Domain.World.Map.PathFinder;

namespace Standalone.IoC;

public static class Container
{
    internal static Assembly[] AssemblyCache => AppDomain.CurrentDomain.GetAssemblies().AsParallel().Where(assembly =>
        !assembly.IsDynamic &&
        !assembly.FullName.StartsWith("System.") &&
        !assembly.FullName.StartsWith("Microsoft.") &&
        !assembly.FullName.StartsWith("Windows.") &&
        !assembly.FullName.StartsWith("mscorlib,") &&
        !assembly.FullName.StartsWith("Serilog,") &&
        !assembly.FullName.StartsWith("Autofac,") &&
        !assembly.FullName.StartsWith("netstandard,")).ToArray();

    public static IServiceProvider BuildConfigurations()
    {
        var builder = new ServiceCollection();

        var configuration = ConfigurationInjection.GetConfiguration();

        builder
            .AddConfigurations(configuration)
            .AddLogger(configuration);

        return builder
            .BuildServiceProvider()
            .Verify(builder);
    }

    public static IServiceProvider BuildAll()
    {
        var builder = new ServiceCollection();

        //tools
        builder.AddSingleton<IPathFinder, PathFinder>();
        builder.AddSingleton<IWalkToMechanism, WalkToMechanism>();

        builder.RegisterPacketHandlers();

        builder.AddSingleton<IScheduler, OptimizedScheduler>();
        builder.AddSingleton<IDispatcher, Dispatcher>();
        builder.AddSingleton<IPersistenceDispatcher, PersistenceDispatcher>();

        //world
        builder.AddSingleton<IMap, Map>();
        builder.AddSingleton<World>();

        var configuration = ConfigurationInjection.GetConfiguration();

        builder.AddFactories()
            .AddLogger(configuration)  // Moved logger configuration before services
            .AddServices(configuration)
            .AddLoaders()
            .AddDatabases(configuration)
            .AddRepositories()
            .AddConfigurations(configuration)
            .AddNetwork()
            .AddEvents()
            .AddManagers()
            .AddCommands()
            .AddLua()
            .Register()
            .AddJobs()
            .AddCommands()
            .AddRoutines()
            .AddDataStores();

        //creature
        builder.AddSingleton<ICreatureGameInstance, CreatureGameInstance>();

        //Waiting Queue Manager
        builder.AddSingleton<IWaitingQueueManager, WaitingQueueManager>();

        builder.AddSingleton(typeof(IMemoryCache), new MemoryCache(new MemoryCacheOptions()));

        return builder
            .BuildServiceProvider()
            .Verify(builder);
    }

    private static void RegisterPacketHandlers(this IServiceCollection builder)
    {
        var assemblies = Assembly.GetAssembly(typeof(PacketHandler));
        builder.RegisterAssemblyTypes(assemblies);
    }

    private static IServiceCollection AddCommands(this IServiceCollection builder)
    {
        var assembly = Assembly.GetAssembly(typeof(PlayerLogInCommand));
        builder.RegisterAssemblyTypes(assembly);
        return builder;
    }
}