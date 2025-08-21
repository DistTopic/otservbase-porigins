using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using PoriginsServer.Networking.Packets.Outgoing;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Events.Player;

public class NotificationSentEventHandler
{
    private readonly IGameServer game;

    public NotificationSentEventHandler(IGameServer game)
    {
        this.game = game;
    }

    public void Execute(IThing thing, string message, TextMessageOutgoingType type)
    {
        if (thing is not IPlayer player) return;
        if (!game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection)) return;

        connection.OutgoingPackets.Enqueue(new TextMessagePacket(message,
            type));
        connection.Send();
    }
}