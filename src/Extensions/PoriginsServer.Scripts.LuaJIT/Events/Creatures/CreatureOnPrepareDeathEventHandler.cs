using Domain.Common.Contracts;
using Domain.Common.Contracts.Creatures;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Interfaces;

namespace PoriginsServer.Scripts.LuaJIT.Events.Creatures;

public class CreatureOnPrepareDeathEventHandler : IGameEventHandler
{
    private readonly ICreatureEvents _creatureEvents;

    public CreatureOnPrepareDeathEventHandler(ICreatureEvents creatureEvents)
    {
        _creatureEvents = creatureEvents;
    }

    public void Execute(ICombatActor actor, ICombatActor killer, int realDamage)
    {
        foreach (var creatureEvent in _creatureEvents.GetCreatureEvents(actor.CreatureId,
                     CreatureEventType.CREATURE_EVENT_PREPAREDEATH))
            creatureEvent.ExecuteOnPrepareDeath(actor, killer, realDamage);
    }
}