using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Handlers;

public interface IPacketHandler
{
    void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection);
}