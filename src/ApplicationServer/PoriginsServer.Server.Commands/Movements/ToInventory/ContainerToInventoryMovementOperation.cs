using Domain.Common.Contracts.Creatures;
using Domain.Common.Location;
using PoriginsServer.Networking.Packets.Incoming;
using PoriginsServer.Server.Common.Contracts.Scripts;

namespace PoriginsServer.Server.Commands.Movements.ToInventory;

public class ContainerToInventoryMovementOperation
{
    public static void Execute(IPlayer player,
        ItemThrowPacket itemThrow,
        IScriptManager scriptManager)
    {
        var container = player.Containers[itemThrow.FromLocation.ContainerId];

        var item = container[itemThrow.FromLocation.ContainerSlot];

        if (item is null) return;

        if (!item.IsPickupable) return;

        if (scriptManager.MoveEvents.EquipItem(player, item, itemThrow.ToLocation.Slot, false).HasValue)
            return;

        player.MoveItem(item, container, player.Inventory, itemThrow.Count,
            (byte)itemThrow.FromLocation.ContainerSlot, (byte)itemThrow.ToLocation.Slot);
    }

    public static bool IsApplicable(ItemThrowPacket itemThrowPacket)
    {
        return itemThrowPacket.FromLocation.Type == LocationType.Container
               && itemThrowPacket.ToLocation.Type == LocationType.Slot;
    }
}