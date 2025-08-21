using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Outgoing.Chat;

public class PlayerUpdateVipStatusPacket : OutgoingPacket
{
    private readonly VipStatus status;
    private readonly uint playerId;

    public PlayerUpdateVipStatusPacket(uint playerId, VipStatus status)
    {
        this.playerId = playerId;
        this.status = status;
    }

    public override void WriteToMessage(INetworkMessage message)
    {
        // Use 0xD3 for VIP status updates like ForgottenServer
        message.AddByte((byte)GameOutgoingPacketType.OnlineStatusVip); // 0xD3
        message.AddUInt32(playerId);
        message.AddByte((byte)status); // VipStatus enum value
    }
}