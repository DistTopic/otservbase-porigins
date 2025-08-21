using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items.Types.Usable;
using Domain.Common.Contracts.World;
using Domain.Common.Contracts.World.Tiles;
using PoriginsServer.Networking.Packets.Outgoing.Effect;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Events.Items;

public class ItemUsedOnTileEventHandler
{
    private readonly IGameCreatureManager _creatureManager;
    private readonly IMap _map;

    public ItemUsedOnTileEventHandler(IGameCreatureManager creatureManager, IMap map)
    {
        _creatureManager = creatureManager;
        _map = map;
    }

    public void Execute(ICreature usedBy, ITile onTile, IUsableOnTile item)
    {
        foreach (var spectator in _map.GetPlayersAtPositionZone(usedBy.Location))
        {
            if (!_creatureManager.GetPlayerConnection(spectator.CreatureId, out var connection)) continue;

            if (item.Metadata.ShootType != default)
                connection.OutgoingPackets.Enqueue(new DistanceEffectPacket(usedBy.Location, onTile.Location,
                    (byte)item.Metadata.ShootType));
            connection.Send();
        }
    }
}