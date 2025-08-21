using System.Collections.Generic;
using System.Linq;
using Domain.Common.Contracts.Creatures;
using PoriginsServer.Networking.EventHandlers;
using PoriginsServer.Server.Helpers;

namespace PoriginsServer.Server.Events.Subscribers;

public class FactoryEventSubscriber
{
    private readonly IEnumerable<ICreatureEventSubscriber> _creatureEventSubscribers;
    private readonly ICreatureFactory _creatureFactory;

    public FactoryEventSubscriber(ICreatureFactory creatureFactory,
        IEnumerable<ICreatureEventSubscriber> creatureEventSubscribers)
    {
        _creatureFactory = creatureFactory;
        _creatureEventSubscribers = creatureEventSubscribers;
    }

    public void AttachEvents()
    {
        _creatureFactory.OnCreatureCreated += OnCreatureCreated;
    }

    private void OnCreatureCreated(ICreature creature)
    {
        AttachEvents(creature);
        AttachNetworkEvents(creature);
    }

    private void AttachEvents(ICreature creature)
    {
        _creatureEventSubscribers.AsParallel().ForAll(subscriber =>
        {
            subscriber?.Subscribe(creature);
        });
    }

    private static void AttachNetworkEvents(ICreature creature)
    {
        var networkEventHandlerTypes = typeof(INetworkEventHandler<>).Assembly
            .GetTypes()
            .Where(x => typeof(INetworkEventHandler<ICreature>).IsAssignableFrom(x) && !x.IsInterface && !x.IsAbstract);

        networkEventHandlerTypes.AsParallel().ForAll(eventHandler =>
        {
            var networkEventHandler = IoC.GetInstance<INetworkEventHandler<ICreature>>(eventHandler);
            networkEventHandler?.Subscribe(creature);
        });
    }
}