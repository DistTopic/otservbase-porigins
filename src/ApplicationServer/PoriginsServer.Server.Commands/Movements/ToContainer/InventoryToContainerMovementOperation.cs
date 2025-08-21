using Domain.Common.Contracts.Creatures;
using Domain.Common.Location;
using PoriginsServer.Networking.Packets.Incoming;
using PoriginsServer.Server.Common.Contracts.Scripts;

namespace PoriginsServer.Server.Commands.Movements.ToContainer;

public class InventoryToContainerMovementOperation
{
    public static void Execute(
        IPlayer player,
        ItemThrowPacket itemThrow,
        IScriptManager scriptManager)
    {
        var container = player.Containers[itemThrow.ToLocation.ContainerId];

        if (container is null) return;

        var item = player.Inventory[itemThrow.FromLocation.Slot];

        if (item is null) return;
        if (!item.IsPickupable) return;

        if (scriptManager.MoveEvents.DeEquipItem(player, item, itemThrow.FromLocation.Slot, false).HasValue)
            return;

        player.MoveItem(item, player.Inventory, container, itemThrow.Count, (byte)itemThrow.FromLocation.Slot,
            (byte)itemThrow.ToLocation.ContainerSlot);
    }

    public static bool IsApplicable(ItemThrowPacket itemThrowPacket)
    {
        return itemThrowPacket.FromLocation.Type == LocationType.Slot
               && itemThrowPacket.ToLocation.Type == LocationType.Container;
    }
}