using Domain.Common.Contracts;
using Domain.Common.Contracts.Creatures;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Interfaces;
using Serilog;

namespace PoriginsServer.Scripts.LuaJIT.Events.Creatures;

public class CreatureOnThinkEventHandler : IGameEventHandler
{
    private readonly ICreatureEvents _creatureEvents;
    private readonly ILogger _logger;
    private readonly INpcs _npcs;

    public CreatureOnThinkEventHandler(
        ICreatureEvents creatureEvents,
        INpcs npcs,
        ILogger logger)
    {
        _creatureEvents = creatureEvents;
        _npcs = npcs;
        _logger = logger;
    }

    public void Execute(ICreature creature, int interval)
    {
        foreach (var creatureEvent in _creatureEvents.GetCreatureEvents(creature.CreatureId,
                     CreatureEventType.CREATURE_EVENT_THINK))
            creatureEvent.ExecuteOnThink(creature, interval);

        if (creature is INpc npc)
        {
            var npcEvent = _npcs.GetEvents(npc.Name);

            if (npcEvent == null ||
                npcEvent.Events == null ||
                npcEvent.Events.Count == 0 ||
                !npcEvent.Events.TryGetValue(NpcsEventType.NPCS_EVENT_THINK, out var onThinkEvent) ||
                !onThinkEvent.HasValue)
                return;

            // onThink(self, interval)
            var callback = new CreatureCallback(npcEvent.LuaScriptInterface, creature, _logger);
            if (callback.StartScriptInterface(onThinkEvent.Value))
            {
                callback.PushSpecificCreature(creature);
                callback.PushNumber(interval);

                if (callback.PersistLuaState())
                    return;
            }
        }
    }
}