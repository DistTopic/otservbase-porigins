using Domain.Chat;
using Domain.Common.Contracts.Creatures;
using PoriginsServer.Networking.Packets.Outgoing.Chat;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Events.Chat;

public class ChatMessageAddedEventHandler
{
    private readonly IGameServer game;

    public ChatMessageAddedEventHandler(IGameServer game)
    {
        this.game = game;
    }

    public void Execute(ISociableCreature player, ChatChannel chatChannel, SpeechType speechType, string message)
    {
        if (chatChannel is null) return;
        if (string.IsNullOrWhiteSpace(message)) return;

        foreach (var user in chatChannel.Users)
        {
            if (!game.CreatureManager.GetPlayerConnection(user.Player.CreatureId, out var connection)) continue;
            connection.OutgoingPackets.Enqueue(new MessageToChannelPacket(player, speechType, message,
                chatChannel.Id));
            connection.Send();
        }
    }
}