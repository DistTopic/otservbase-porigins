using Domain.Common;
using Domain.Common.Creatures;
using PoriginsServer.Networking.Packets.Outgoing;
using PoriginsServer.Networking.Packets.Outgoing.Effect;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Events.Player;

public class PlayerOperationFailedEventHandler(IGameServer game)
{
    public void Execute(uint playerId, string message, EffectT effect = EffectT.None)
    {
        if (!game.CreatureManager.GetPlayerConnection(playerId, out var connection)) return;

        connection.OutgoingPackets.Enqueue(new TextMessagePacket(message,
            TextMessageOutgoingType.MESSAGE_STATUS_DEFAULT));

        if (effect != EffectT.None && game.CreatureManager.TryGetPlayer(playerId, out var player))
            connection.OutgoingPackets.Enqueue(new MagicEffectPacket(player.Location, effect));

        connection.Send();
    }

    public void Execute(uint playerId, InvalidOperation invalidOperation, EffectT effect = EffectT.None)
    {
        if (!game.CreatureManager.GetPlayerConnection(playerId, out var connection)) return;

        connection.OutgoingPackets.Enqueue(new TextMessagePacket(TextMessageOutgoingParser.Parse(invalidOperation),
            TextMessageOutgoingType.MESSAGE_STATUS_DEFAULT));

        if (effect != EffectT.None && game.CreatureManager.TryGetPlayer(playerId, out var player))
            connection.OutgoingPackets.Enqueue(new MagicEffectPacket(player.Location, effect));

        connection.Send();
    }
}