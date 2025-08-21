using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.World;
using Domain.Common.Helpers;
using PoriginsServer.Networking.Packets.Outgoing.Item;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Scripts;

namespace PoriginsServer.Server.Events.Tiles;

public class ThingAddedToTileEventHandler(IGameServer game, IScriptManager scriptManager)
{
    public void Execute(IThing thing, ICylinder cylinder)
    {
        if (Guard.AnyNull(cylinder, cylinder.TileSpectators, thing)) return;
        var tile = cylinder.ToTile;
        if (tile.IsNull()) return;

        var spectators = cylinder.TileSpectators;

        foreach (var spectator in spectators)
        {
            if (!game.CreatureManager.GetPlayerConnection(spectator.Spectator.CreatureId, out var connection))
                continue;

            if (spectator.Spectator is not IPlayer player) continue;

            if (!player.CanSee(thing.Location)) continue;

            connection.OutgoingPackets.Enqueue(new AddTileItemPacket((IItem)thing, spectator.ToStackPosition));

            connection.Send();
        }

        scriptManager.MoveEvents.ItemMove(thing as IItem, cylinder.ToTile, true);
    }
}