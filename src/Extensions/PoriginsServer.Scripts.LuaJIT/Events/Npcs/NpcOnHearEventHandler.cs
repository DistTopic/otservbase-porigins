using Domain.Chat;
using Domain.Common.Contracts;
using Domain.Common.Contracts.Creatures;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Interfaces;
using Serilog;

namespace PoriginsServer.Scripts.LuaJIT.Events.Npcs;

public class NpcOnHearEventHandler(INpcs npcs, ILogger logger) : IGameEventHandler
{
    public void Execute(ICreature from, ISociableCreature receiver, SpeechType speechType, string message)
    {
        var npcEvent = npcs.GetEvents(receiver.Name);
        if (npcEvent == null ||
            npcEvent.Events == null ||
            npcEvent.Events.Count == 0 ||
            !npcEvent.Events.TryGetValue(NpcsEventType.NPCS_EVENT_SAY, out var onSayEvent) ||
            !onSayEvent.HasValue)
            return;

        // onCreatureSay(self, creature, type, message)
        var callback = new CreatureCallback(npcEvent.LuaScriptInterface, receiver, logger);
        if (callback.StartScriptInterface(onSayEvent.Value))
        {
            callback.PushSpecificCreature(receiver as INpc);
            callback.PushCreature(from);
            callback.PushNumber((int)speechType);
            callback.PushString(message);
        }

        if (callback.PersistLuaState())
            return;
    }
}