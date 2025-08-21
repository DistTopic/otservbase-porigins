using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Services;
using Domain.Common.Contracts.World;
using Domain.Common.Contracts.World.Tiles;
using Domain.Common.Location;
using PoriginsServer.Networking.Packets.Incoming;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Commands.Movements.ToContainer;

public class MapToContainerMovementOperation
{
    private readonly IItemMovementService _itemMovementService;

    public MapToContainerMovementOperation(IItemMovementService itemMovementService)
    {
        _itemMovementService = itemMovementService;
    }

    public void Execute(IPlayer player, IGameServer game, IMap map, ItemThrowPacket itemThrow)
    {
        MapToContainer(player, map, itemThrow);
    }

    private void MapToContainer(IPlayer player, IMap map, ItemThrowPacket itemThrow)
    {
        var tile = map[itemThrow.FromLocation];

        if (tile is not IDynamicTile fromTile) return;
        var item = fromTile.TopDownItemOnStack;

        if (item is null) return;
        if (!item.IsPickupable) return;

        var container = player.Containers[itemThrow.ToLocation.ContainerId];
        if (container is null) return;

        _itemMovementService.Move(player, item, fromTile, container,
            itemThrow.Count, 0, (byte)itemThrow.ToLocation.ContainerSlot);
    }

    public static bool IsApplicable(ItemThrowPacket itemThrowPacket)
    {
        return itemThrowPacket.FromLocation.Type == LocationType.Ground
               && itemThrowPacket.ToLocation.Type == LocationType.Container;
    }
}