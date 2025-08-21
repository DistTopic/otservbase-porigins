using Domain.Common.Contracts.Creatures;
using Domain.Common.Creatures;
using Domain.Common.Texts;
using PoriginsServer.Networking.Packets.Outgoing;
using PoriginsServer.Networking.Packets.Outgoing.Effect;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Events.Player;

public class PlayerExhaustedEventHandler
{
    private readonly IGameServer game;

    public PlayerExhaustedEventHandler(IGameServer game)
    {
        this.game = game;
    }

    public void Execute(IPlayer player)
    {
        if (!game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection)) return;

        connection.OutgoingPackets.Enqueue(new MagicEffectPacket(player.Location, EffectT.Puff));
        connection.OutgoingPackets.Enqueue(new TextMessagePacket(TextConstants.YOU_ARE_EXHAUSTED,
            TextMessageOutgoingType.Small));

        connection.Send();
    }
}