using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Incoming.Chat;

public class OpenPrivateChannelPacket : IncomingPacket
{
    public OpenPrivateChannelPacket(IReadOnlyNetworkMessage message)
    {
        Receiver = message.GetString();
    }

    public string Receiver { get; }
}