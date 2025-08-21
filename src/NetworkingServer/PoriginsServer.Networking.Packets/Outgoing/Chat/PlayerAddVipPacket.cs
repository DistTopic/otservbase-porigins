using System;
using System.Collections.Generic;
using System.Linq;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Outgoing.Chat;

public class PlayerAddVipPacket : OutgoingPacket
{
    private readonly uint playerId;
    private readonly string playerName;
    private readonly string description;
    private readonly uint icon;
    private readonly bool notify;
    private readonly VipStatus status;
    private readonly List<byte> groupIds;

    public PlayerAddVipPacket(uint playerId, string playerName, VipStatus status = VipStatus.Online, string description = "", uint icon = 0, bool notify = false, List<byte> groupIds = null)
    {
        this.playerId = playerId;
        this.playerName = playerName ?? "";
        this.description = description ?? "";
        this.icon = icon;
        this.notify = notify;
        this.status = status;
        this.groupIds = groupIds ?? new List<byte>();
    }

    public override void WriteToMessage(INetworkMessage message)
    {
        message.AddByte((byte)GameOutgoingPacketType.AddVip);

        message.AddUInt32(playerId);
        message.AddString(playerName);
        message.AddString(description);
        message.AddUInt32(Math.Min(10u, icon)); // Max icon is 10 like in Canary
        message.AddByte(notify ? (byte)1 : (byte)0);
        message.AddByte((byte)status); // VipStatus enum value
        
        // VIP groups this player belongs to (like ForgottenServer)
        message.AddByte((byte)groupIds.Count);
        foreach (var groupId in groupIds)
        {
            message.AddByte(groupId);
        }
    }
}