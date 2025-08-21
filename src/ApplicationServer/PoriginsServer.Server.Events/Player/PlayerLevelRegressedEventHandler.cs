using Domain.Common.Creatures;
using Domain.Common.Parsers;
using PoriginsServer.Networking.Packets.Outgoing;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Server.Events.Player;

public class PlayerLevelRegressedEventHandler : PlayerLevelChangeEventHandler
{
    public PlayerLevelRegressedEventHandler(IGameServer game) : base(game)
    {
    }

    protected override void SendLevelChangeMessage(SkillType skillType, IConnection connection, int fromLevel,
        int toLevel)
    {
        connection.OutgoingPackets.Enqueue(new TextMessagePacket(
            MessageParser.GetSkillRegressedMessage(skillType, fromLevel, toLevel),
            TextMessageOutgoingType.MESSAGE_EVENT_ADVANCE));
    }
}