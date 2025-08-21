using System.Reflection;
using Domain.Common.Contracts.Creatures;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Scripts.LuaJIT;

public class AttachEventLoaders(
    ICreatureFactory creatureFactory,
    IEnumerable<ICreatureEventSubscriber> creatureEventSubscribers)
    : IRunBeforeLoaders
{
    public void Run()
    {
        creatureFactory.OnCreatureCreated += OnCreatureCreated;
    }

    private void OnCreatureCreated(ICreature creature)
    {
        AttachEvents(creature);
    }

    private void AttachEvents(ICreature creature)
    {
        var gameEventSubscriberTypes =
            Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(x => x.IsAssignableTo(typeof(ICreatureEventSubscriber)))
                .Select(x => x.FullName)
                .ToHashSet();

        creatureEventSubscribers.AsParallel().ForAll(subscriber =>
        {
            if (!gameEventSubscriberTypes.Contains(subscriber.GetType().FullName)) return;

            subscriber?.Subscribe(creature);
        });
    }
}