using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.World;
using PoriginsServer.Networking.Packets.Outgoing.Creature;
using PoriginsServer.Networking.Packets.Outgoing.Player;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Events.Creature;

public class CreatureHealedEventHandler
{
    private readonly IGameServer game;
    private readonly IMap map;

    public CreatureHealedEventHandler(IMap map, IGameServer game)
    {
        this.map = map;
        this.game = game;
    }

    public void Execute(ICreature healedCreature, ICreature healer, ushort amount)
    {
        foreach (var spectator in map.GetPlayersAtPositionZone(healedCreature.Location))
        {
            if (!game.CreatureManager.GetPlayerConnection(spectator.CreatureId, out var connection)) continue;

            if (Equals(healedCreature, spectator)) //myself
                connection.OutgoingPackets.Enqueue(new PlayerStatusPacket((IPlayer)healedCreature));

            connection.OutgoingPackets.Enqueue(new CreatureHealthPacket(healedCreature));

            connection.Send();
        }
    }
}