using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Services;
using Domain.Common.Creatures.Structs;
using Domain.Common.Location;
using PoriginsServer.Networking.Packets.Incoming;

namespace PoriginsServer.Server.Commands.Movements;

public class ToMapMovementOperation
{
    public static void Execute(IPlayer player, ItemThrowPacket itemThrow, IToMapMovementService toMapMovementService)
    {
        var movementParams = new MovementParams(itemThrow.FromLocation, itemThrow.ToLocation, itemThrow.Count);
        toMapMovementService.Move(player, movementParams);
    }

    public static bool IsApplicable(ItemThrowPacket itemThrowPacket)
    {
        return itemThrowPacket.ToLocation.Type == LocationType.Ground;
    }
}