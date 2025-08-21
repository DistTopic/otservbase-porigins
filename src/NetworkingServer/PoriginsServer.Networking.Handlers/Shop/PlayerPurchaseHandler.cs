using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Services;
using PoriginsServer.Networking.Packets.Incoming.Shop;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Common.Contracts.Tasks;
using PoriginsServer.Server.Tasks;

namespace PoriginsServer.Networking.Handlers.Shop;

public class PlayerPurchaseHandler(
    IDealTransaction dealTransaction,
    IItemTypeStore itemTypeStore,
    IGameCreatureManager creatureManager,
    IItemClientServerIdMapStore itemClientServerIdMapStore,
    IDispatcher dispatcher) : PacketHandler
{
    public override void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        var playerPurchasePacket = new PlayerPurchasePacket(message);
        if (!creatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        var serverId = itemClientServerIdMapStore.Get(playerPurchasePacket.ItemClientId);

        if (!itemTypeStore.TryGetValue(serverId, out var itemType)) return;

        dispatcher.AddEvent(new Event(() =>
            dealTransaction?.PlayerBuyItem(player, player.TradingWithNpc, itemType, playerPurchasePacket.Amount,
                playerPurchasePacket.IgnoreCapacity, playerPurchasePacket.InBackpacks)));
    }
}