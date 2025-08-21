using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Common.Contracts.Creatures.Players;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Outgoing.Chat;

/// <summary>
/// Sends VIP Groups list to client (packet 0xD4)
/// Follows Canary's sendVIPGroups implementation exactly
/// </summary>
public class VipGroupsListPacket : OutgoingPacket
{
    private readonly IReadOnlyDictionary<byte, IVipGroup> groups;
    private readonly byte maxGroups;

    public VipGroupsListPacket(IReadOnlyDictionary<byte, IVipGroup> groups, byte maxGroups = 20)
    {
        this.groups = groups ?? throw new ArgumentNullException(nameof(groups));
        this.maxGroups = maxGroups;
    }

    public override void WriteToMessage(INetworkMessage message)
    {
        message.AddByte(0xD4); // VIP Groups packet type
        
        // Send all groups including "No Group" (ID 1) - it should be visible to the client
        var groupsList = groups.Values.ToList();
        message.AddByte((byte)groupsList.Count); // vipGroups.size()
        
        foreach (var group in groupsList)
        {
            message.AddByte(group.Id);
            message.AddString(group.Name);
            message.AddByte(group.IsCustomizable ? (byte)0x01 : (byte)0x00); // 0x00 = not Customizable, 0x01 = Customizable
        }
        
        message.AddByte((byte)(maxGroups - groupsList.Count)); // max vip groups - current groups
    }
}
