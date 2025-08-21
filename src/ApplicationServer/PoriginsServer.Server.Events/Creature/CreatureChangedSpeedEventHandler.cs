using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.World;
using PoriginsServer.Networking.Packets.Outgoing.Creature;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Events.Creature;

public class CreatureChangedSpeedEventHandler
{
    private readonly IGameServer game;
    private readonly IMap map;

    public CreatureChangedSpeedEventHandler(IMap map, IGameServer game)
    {
        this.map = map;
        this.game = game;
    }

    public void Execute(IWalkableCreature creature, ushort speed, ushort baseSpeed)
    {
        foreach (var spectator in map.GetPlayersAtPositionZone(creature.Location))
        {
            if (!game.CreatureManager.GetPlayerConnection(spectator.CreatureId, out var connection)) continue;
            connection.OutgoingPackets.Enqueue(new CreatureChangeSpeedPacket(creature.CreatureId, speed, baseSpeed));
            connection.Send();
        }
    }
}