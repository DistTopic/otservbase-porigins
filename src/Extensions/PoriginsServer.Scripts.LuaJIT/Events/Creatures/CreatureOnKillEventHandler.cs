using Domain.Common;
using Domain.Creatures.Models.Bases.Events;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Interfaces;

namespace PoriginsServer.Scripts.LuaJIT.Events.Creatures;

public class CreatureOnKillEventHandler(ICreatureEvents creatureEvents) : IApplicationEventHandler<CreatureKillEvent>
{
    public void Handle(CreatureKillEvent @event)
    {
        foreach (var creatureEvent in creatureEvents.GetCreatureEvents(@event.Killer.CreatureId,
                     CreatureEventType.CREATURE_EVENT_KILL))
            creatureEvent.ExecuteOnKill(@event.Killer, @event.Victim, @event.LastHit);
    }
}