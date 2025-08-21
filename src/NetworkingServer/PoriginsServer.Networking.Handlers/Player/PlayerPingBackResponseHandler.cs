using PoriginsServer.Networking.Packets.Outgoing;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Handlers.Player;

public sealed class PlayerPingBackResponseHandler : PacketHandler
{
    public override void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        connection.Send(new PingBackPacket());
    }
}