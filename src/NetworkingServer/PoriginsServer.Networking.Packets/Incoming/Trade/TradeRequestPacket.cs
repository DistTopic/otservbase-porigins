using Domain.Common.Location.Structs;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Incoming.Trade;

public class TradeRequestPacket : IncomingPacket
{
    public TradeRequestPacket(IReadOnlyNetworkMessage message)
    {
        Location = message.GetLocation();
        ClientId = message.GetUInt16();
        StackPosition = message.GetByte();
        PlayerId = message.GetUInt32();
    }

    public uint PlayerId { get; }
    public byte StackPosition { get; }
    public ushort ClientId { get; }
    public Location Location { get; }
}