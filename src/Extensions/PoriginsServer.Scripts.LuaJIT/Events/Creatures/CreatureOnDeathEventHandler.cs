using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Creatures.Events;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Interfaces;

namespace PoriginsServer.Scripts.LuaJIT.Events.Creatures;

public class CreatureOnDeathEventHandler(ICreatureEvents creatureEvents) : IApplicationEventHandler<CreatureDeathEvent>
{
    public void Handle(CreatureDeathEvent @event)
    {
        //TODO: we need to move this to the CreatureDeathEventHandler in the Events project
        foreach (var creatureEvent in creatureEvents.GetCreatureEvents(@event.DeadCreature.CreatureId,
                     CreatureEventType.CREATURE_EVENT_DEATH))
            creatureEvent.ExecuteOnDeath(@event.DeadCreature, @event.DeadCreature.Corpse as IItem,
                @event.Attacker as ICreature, null, false, false);
    }
}