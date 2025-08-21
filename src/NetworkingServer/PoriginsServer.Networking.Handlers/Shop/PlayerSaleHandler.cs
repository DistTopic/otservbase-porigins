using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Services;
using PoriginsServer.Networking.Packets.Incoming.Shop;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Common.Contracts.Tasks;
using PoriginsServer.Server.Tasks;

namespace PoriginsServer.Networking.Handlers.Shop;

public class PlayerSaleHandler(
    IDealTransaction dealTransaction,
    IItemTypeStore itemTypeStore,
    IGameCreatureManager creatureManager,
    IItemClientServerIdMapStore itemClientServerIdMapStore,
    IDispatcher dispatcher) : PacketHandler
{
    public override void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        var playerSalePacket = new PlayerSalePacket(message);
        if (!creatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        var serverId = itemClientServerIdMapStore.Get(playerSalePacket.ItemClientId);

        if (!itemTypeStore.TryGetValue(serverId, out var itemType)) return;

        dispatcher.AddEvent(new Event(() =>
            dealTransaction?.PlayerSellItem(player, player.TradingWithNpc, itemType, playerSalePacket.Amount,
                playerSalePacket.IgnoreEquipped)));
    }
}