using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items.Types;
using PoriginsServer.Networking.Packets.Outgoing.Player;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Events.Player.Containers;

public class PlayerClosedContainerEventHandler
{
    private readonly IGameServer _game;

    public PlayerClosedContainerEventHandler(IGameServer game)
    {
        _game = game;
    }

    public void Execute(IPlayer player, byte containerId, IContainer container)
    {
        if (!_game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection)) return;

        connection.OutgoingPackets.Enqueue(new CloseContainerPacket(containerId));
        connection.Send();
    }
}