using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Handlers;

public abstract class PacketHandler : IPacketHandler
{
    public abstract void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection);
}