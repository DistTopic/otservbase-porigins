using Domain.Common.Contracts.Creatures;
using PoriginsServer.Networking.Packets.Outgoing.Player;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Events.Player;

public class PlayerManaChangedEventHandler
{
    private readonly IGameServer game;

    public PlayerManaChangedEventHandler(IGameServer game)
    {
        this.game = game;
    }

    public void Execute(IPlayer player)
    {
        if (!game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection)) return;
        connection.OutgoingPackets.Enqueue(new PlayerStatusPacket(player));
        connection.Send();
    }
}