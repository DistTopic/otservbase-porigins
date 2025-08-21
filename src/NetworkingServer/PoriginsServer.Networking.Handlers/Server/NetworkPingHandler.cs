using PoriginsServer.Networking.Packets.Incoming.Server;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Common.Contracts.Tasks;
using PoriginsServer.Server.Tasks;

namespace PoriginsServer.Networking.Handlers.Server;

public class NetworkPingHandler : PacketHandler
{
    private readonly IDispatcher _dispatcher;

    public NetworkPingHandler(IDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    public override void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        var packet = new NetworkPingPacket(message);

        _dispatcher.AddEvent(new Event(() => connection.Send(new Packets.Outgoing.Custom.NetworkPingPacket
        {
            PingId = packet.PingId
        })));
    }
}