using System;
using System.Collections.Generic;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Outgoing.Bestiary;

/// <summary>
/// Bestiary charms packet based on Canary implementation
/// </summary>
public class BestiaryCharmsPacket : OutgoingPacket
{
    private readonly ulong resetAllCharmsCost;
    private readonly List<CharmData> charms;

    public BestiaryCharmsPacket(ulong resetAllCharmsCost, List<CharmData> charms)
    {
        this.resetAllCharmsCost = resetAllCharmsCost;
        this.charms = charms ?? new List<CharmData>();
    }

    public override void WriteToMessage(INetworkMessage message)
    {
        message.AddByte((byte)GameOutgoingPacketType.BestiaryCharms); // 0xD8
        message.AddUInt64(resetAllCharmsCost);
        
        message.AddByte((byte)charms.Count);
        foreach (var charm in charms)
        {
            message.AddByte(charm.Id);
            message.AddByte(charm.Tier);
            
            if (charm.RaceId > 0)
            {
                message.AddByte(0x01); // Has race assigned
                message.AddUInt16(charm.RaceId);
                message.AddUInt32(charm.RemoveCost);
            }
            else
            {
                message.AddByte(0x00); // No race assigned
            }
        }
    }
}

/// <summary>
/// Charm data structure based on Canary implementation
/// </summary>
public class CharmData
{
    public byte Id { get; set; }
    public byte Tier { get; set; }
    public ushort RaceId { get; set; }
    public uint RemoveCost { get; set; }
}
