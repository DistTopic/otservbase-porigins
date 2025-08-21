using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Outgoing.Bestiary;

/// <summary>
/// Bestiary entry changed notification packet based on Canary implementation
/// </summary>
public class BestiaryEntryChangedPacket : OutgoingPacket
{
    private readonly ushort raceId;

    public BestiaryEntryChangedPacket(ushort raceId)
    {
        this.raceId = raceId;
    }

    public override void WriteToMessage(INetworkMessage message)
    {
        message.AddByte((byte)GameOutgoingPacketType.BestiaryEntryChanged); // 0xD9
        message.AddUInt16(raceId);
    }
}
