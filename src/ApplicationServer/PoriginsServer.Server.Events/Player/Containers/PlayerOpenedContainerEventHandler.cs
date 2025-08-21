using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items.Types;
using PoriginsServer.Networking.Packets.Outgoing.Player;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Configurations;

namespace PoriginsServer.Server.Events.Player.Containers;

public class PlayerOpenedContainerEventHandler
{
    private readonly ClientConfiguration _clientConfiguration;
    private readonly IGameServer game;

    public PlayerOpenedContainerEventHandler(IGameServer game, ClientConfiguration clientConfiguration)
    {
        this.game = game;
        _clientConfiguration = clientConfiguration;
    }

    public void Execute(IPlayer player, byte containerId, IContainer container)
    {
        SendContainerPacket(player, containerId, container);
    }

    private void SendContainerPacket(IPlayer player, byte containerId, IContainer container)
    {
        if (!game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection)) return;

        connection.OutgoingPackets.Enqueue(new OpenContainerPacket(container, containerId)
        {
            WithDescription = connection.OtcV8Version > 0 && _clientConfiguration.OtcV8.GameItemTooltip
        });
        connection.Send();
    }
}