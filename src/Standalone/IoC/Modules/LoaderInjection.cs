using Microsoft.Extensions.DependencyInjection;
using PoriginsServer.Loaders.Groups;
using PoriginsServer.Loaders.Interfaces;
using PoriginsServer.Loaders.Items;
using PoriginsServer.Loaders.Monsters;
using PoriginsServer.Loaders.Quest;
using PoriginsServer.Loaders.Spawns;
using PoriginsServer.Loaders.Spells;
using PoriginsServer.Loaders.Vocations;
using PoriginsServer.Loaders.World;
using PoriginsServer.Server.Common.Contracts;

namespace Standalone.IoC.Modules;

public static class LoaderInjection
{
    public static IServiceCollection AddLoaders(this IServiceCollection builder)
    {
        builder.AddSingleton<ItemTypeLoader>();
        builder.AddSingleton<WorldLoader>();
        builder.AddSingleton<SpawnLoader>();

        builder
            .AddSingleton<MonsterLoader>()
            .AddSingleton<XmlMonsterConverter>();

        builder.AddSingleton<VocationLoader>();
        builder.RegisterPlayerLoaders();
        builder.RegisterStartupLoaders();
        builder.AddSingleton<SpellLoader>();
        builder.AddSingleton<QuestDataLoader>();
        builder.AddSingleton<GroupLoader>();

        builder.RegisterCustomLoaders();

        builder
            .RegisterAssemblyTypes<IRunBeforeLoaders>(Container.AssemblyCache)
            .RegisterAssemblyTypes<IStartup>(Container.AssemblyCache);

        return builder;
    }

    private static void RegisterPlayerLoaders(this IServiceCollection builder)
    {
        var types = Container.AssemblyCache;
        builder.RegisterAssemblyTypes<IPlayerLoader>(types);
    }

    private static void RegisterStartupLoaders(this IServiceCollection builder)
    {
        var types = Container.AssemblyCache;
        builder.RegisterAssemblyTypes<IStartupLoader>(types);
    }

    private static void RegisterCustomLoaders(this IServiceCollection builder)
    {
        builder.RegisterAssembliesByInterface(typeof(ICustomLoader));
    }
}