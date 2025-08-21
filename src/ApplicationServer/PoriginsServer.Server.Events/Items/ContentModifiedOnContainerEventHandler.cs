using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types;
using Domain.Common.Helpers;
using PoriginsServer.Networking.Packets.Outgoing.Item;
using PoriginsServer.Networking.Packets.Outgoing.Npc;
using PoriginsServer.Networking.Packets.Outgoing.Player;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Configurations;

namespace PoriginsServer.Server.Events.Items;

public class ContentModifiedOnContainerEventHandler
{
    private readonly ClientConfiguration _clientConfiguration;
    private readonly ICoinTypeStore _coinTypeStore;
    private readonly IGameServer game;

    public ContentModifiedOnContainerEventHandler(IGameServer game, ICoinTypeStore coinTypeStore,
        ClientConfiguration clientConfiguration)
    {
        this.game = game;
        _coinTypeStore = coinTypeStore;
        _clientConfiguration = clientConfiguration;
    }

    public void Execute(IPlayer player, ContainerOperation operation, byte containerId, byte slotIndex, IItem item)
    {
        if (Guard.IsNull(player)) return;
        if (!game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection)) return;

        switch (operation)
        {
            case ContainerOperation.ItemRemoved:
                connection.OutgoingPackets.Enqueue(new RemoveItemContainerPacket(containerId, slotIndex, item));
                break;
            case ContainerOperation.ItemAdded:
                connection.OutgoingPackets.Enqueue(new AddItemContainerPacket(containerId, slotIndex, item)
                {
                    ShowItemDescription = connection.OtcV8Version > 0 && _clientConfiguration.OtcV8.GameItemTooltip
                });
                break;
            case ContainerOperation.ItemUpdated:
                connection.OutgoingPackets.Enqueue(new UpdateItemContainerPacket(containerId, slotIndex, item)
                {
                    ShowItemDescription = connection.OtcV8Version > 0 && _clientConfiguration.OtcV8.GameItemTooltip
                });
                break;
        }

        if (item.Parent is IContainer container)
        {
            connection.OutgoingPackets.Enqueue(new OpenContainerPacket(container, containerId)
            {
                WithDescription = connection.OtcV8Version > 0 && _clientConfiguration.OtcV8.GameItemTooltip
            });
        }

        if (Equals(player.Containers[containerId]?.Parent, player) && player.Shopping)
            connection.OutgoingPackets.Enqueue(new SaleItemListPacket(player,
                player.TradingWithNpc?.ShopItems?.Values, _coinTypeStore));

        connection.Send();
    }
}

public enum ContainerOperation
{
    ItemRemoved,
    ItemAdded,
    ItemUpdated
}