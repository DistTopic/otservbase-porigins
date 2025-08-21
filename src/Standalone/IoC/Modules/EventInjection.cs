using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Domain.Common.Contracts;
using Domain.Common.Contracts.Chats;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using PoriginsServer.Networking.EventHandlers;
using PoriginsServer.Server.Events.Creature;
using PoriginsServer.Server.Events.Subscribers;

namespace Standalone.IoC.Modules;

public static class EventInjection
{
    public static IServiceCollection AddEvents(this IServiceCollection builder)
    {
        builder.RegisterServerEvents();
        builder.RegisterGameEvents();
        builder.RegisterNetworkEvents();
        builder.RegisterEventSubscribers();
        builder.AddSingleton<EventSubscriber>();
        builder.AddSingleton<FactoryEventSubscriber>();

        return builder;
    }

    private static void RegisterServerEvents(this IServiceCollection builder)
    {
        var assembly = Assembly.GetAssembly(typeof(CreatureAddedOnMapEventHandler));
        builder.RegisterAssemblyTypes(assembly);
    }

    private static void RegisterNetworkEvents(this IServiceCollection builder)
    {
        builder.RegisterAssembliesByInterface(typeof(INetworkEventHandler<>));
    }

    private static void RegisterGameEvents(this IServiceCollection builder)
    {
        builder.RegisterAssembliesByInterface(typeof(IGameEventHandler));
    }

    private static void RegisterEventSubscribers(this IServiceCollection builder)
    {
        var types = Container.AssemblyCache;

        builder
            .RegisterAssemblyTypes<ICreatureEventSubscriber>(types)
            .RegisterAssemblyTypes<IItemEventSubscriber>(types)
            .RegisterAssemblyTypes<IChatChannelEventSubscriber>(types);
    }
}