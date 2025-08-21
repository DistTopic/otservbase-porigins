using Domain.Common.Contracts;
using Domain.Common.Contracts.Creatures;
using PoriginsServer.Extensions.Events.Creatures;

namespace PoriginsServer.Extensions.Events;

public class CreatureEventSubscriber(CreatureDroppedLootEventHandler creatureDroppedLootEventHandler)
    : ICreatureEventSubscriber, IGameEventSubscriber
{
    public void Subscribe(ICreature creature)
    {
        if (creature is ICombatActor actor) actor.OnDroppedLoot += creatureDroppedLootEventHandler.Execute;
    }

    public void Unsubscribe(ICreature creature)
    {
        if (creature is ICombatActor actor) actor.OnDroppedLoot -= creatureDroppedLootEventHandler.Execute;
    }
}