using Domain.Common.Contracts;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Interfaces;
using Serilog;

namespace PoriginsServer.Scripts.LuaJIT.Events.Npcs;

public class NpcOnSellItemEventHandler(INpcs npcs, ILogger logger) : IGameEventHandler
{
    public void Execute(INpc npc, IPlayer player, IItemType itemType, int amount, uint totalCost, bool ignore)
    {
        var npcEvent = npcs.GetEvents(npc.Name);
        if (npcEvent == null ||
            npcEvent.Events == null ||
            npcEvent.Events.Count == 0 ||
            !npcEvent.Events.TryGetValue(NpcsEventType.NPCS_EVENT_PLAYER_SELL, out var onSellItemEvent) ||
            !onSellItemEvent.HasValue)
            return;

        // npc:onSellItem(player, itemId, subType, amount, ignore, itemName, totalCost)
        var callback = new CreatureCallback(npcEvent.LuaScriptInterface, npc, logger);
        if (callback.StartScriptInterface(onSellItemEvent.Value))
        {
            callback.PushSpecificCreature(npc);
            callback.PushCreature(player);
            callback.PushNumber(itemType.ServerId);
            callback.PushNumber((int)itemType.Group);
            callback.PushNumber(amount);
            callback.PushBoolean(ignore);
            callback.PushString(itemType.Name);
            callback.PushNumber((int)totalCost);
        }

        if (callback.PersistLuaState())
            return;
    }
}