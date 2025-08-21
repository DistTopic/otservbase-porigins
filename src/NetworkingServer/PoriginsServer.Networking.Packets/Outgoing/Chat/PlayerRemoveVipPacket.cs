using System;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Outgoing.Chat;

public class PlayerRemoveVipPacket : OutgoingPacket
{
    private readonly uint playerId;
    private readonly string playerName;
    private readonly string description;
    private readonly uint icon;
    private readonly bool notify;
    private readonly VipStatus status;

    public PlayerRemoveVipPacket(uint playerId, string playerName, bool notify = false, string description = "", uint icon = 0, VipStatus status = VipStatus.Offline)
    {
        this.playerId = playerId;
        this.playerName = playerName ?? "";
        this.description = description ?? "";
        this.icon = icon;
        this.notify = notify;
        this.status = status; // Default to Offline for removal
    }

    public override void WriteToMessage(INetworkMessage message)
    {
        // Use same opcode as AddVip (0xD2) but with VIPSTATUS_OFFLINE (0) to indicate removal
        // This follows ForgottenServer logic where removal is handled via status
        message.AddByte((byte)GameOutgoingPacketType.AddVip); // 0xD2
        
        message.AddUInt32(playerId);
        message.AddString(playerName);
        message.AddString(description);
        message.AddUInt32(Math.Min(10u, icon)); // Max icon is 10
        message.AddByte(notify ? (byte)1 : (byte)0);
        message.AddByte((byte)status); // VipStatus enum value
        message.AddByte(0x00); // vipGroups (placeholder like ForgottenServer)
    }
}