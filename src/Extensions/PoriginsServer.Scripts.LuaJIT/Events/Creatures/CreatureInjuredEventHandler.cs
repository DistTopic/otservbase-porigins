using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Item;
using Domain.Creatures.Events;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Interfaces;

namespace PoriginsServer.Scripts.LuaJIT.Events.Creatures;

public class CreatureInjuredEventHandler(ICreatureEvents creatureEvents)
    : IApplicationEventHandler<CreatureInjuredEvent>
{
    public void Handle(CreatureInjuredEvent @event)
    {
        foreach (var creatureEvent in creatureEvents.GetCreatureEvents(
                     @event.Victim.CreatureId,
                     @event.DamageList.Damage.Type == DamageType.ManaDrain
                         ? CreatureEventType.CREATURE_EVENT_MANACHANGE
                         : CreatureEventType.CREATURE_EVENT_HEALTHCHANGE))
            creatureEvent.ExecuteOnDamageReceivedChange(@event.Victim, @event.Enemy as ICreature, @event.DamageList);
    }
}