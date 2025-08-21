using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Outgoing.Trade;

public class TradeClosePacket : OutgoingPacket
{
    public override void WriteToMessage(INetworkMessage message)
    {
        message.AddByte((byte)GameOutgoingPacketType.TradeClose);
    }
}