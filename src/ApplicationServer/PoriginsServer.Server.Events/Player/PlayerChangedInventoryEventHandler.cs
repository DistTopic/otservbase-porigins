using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Items;
using Domain.Common.Helpers;
using Domain.Creatures.Player.Inventory;
using PoriginsServer.Networking.Packets.Outgoing.Npc;
using PoriginsServer.Networking.Packets.Outgoing.Player;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Configurations;

namespace PoriginsServer.Server.Events.Player;

public class PlayerChangedInventoryEventHandler
{
    private readonly ClientConfiguration _clientConfiguration;
    private readonly ICoinTypeStore _coinTypeStore;
    private readonly IGameServer game;

    public PlayerChangedInventoryEventHandler(IGameServer game, ICoinTypeStore coinTypeStore,
        ClientConfiguration clientConfiguration)
    {
        this.game = game;
        _coinTypeStore = coinTypeStore;
        _clientConfiguration = clientConfiguration;
    }

    public void Execute(IInventory inventory, IItem item, Slot slot, byte amount = 1)
    {
        if (Guard.AnyNull(inventory)) return;

        var player = inventory.Owner;

        if (!game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection)) return;

        connection.OutgoingPackets.Enqueue(new PlayerInventoryItemPacket(player.Inventory, slot)
        {
            ShowItemDescription = connection.OtcV8Version > 0 && _clientConfiguration.OtcV8.GameItemTooltip
        });

        if (player.Shopping)
            connection.OutgoingPackets.Enqueue(new SaleItemListPacket(player,
                player.TradingWithNpc?.ShopItems?.Values, _coinTypeStore));

        connection.Send();
    }

    public void ExecuteOnWeightChanged(IInventory inventory)
    {
        if (Guard.AnyNull(inventory)) return;

        var player = inventory.Owner;

        if (!game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection)) return;

        connection.OutgoingPackets.Enqueue(new PlayerStatusPacket(player));

        connection.Send();
    }
}