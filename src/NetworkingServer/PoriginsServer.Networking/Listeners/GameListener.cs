using PoriginsServer.Networking.Protocols;
using PoriginsServer.Server.Configurations;
using Serilog;

namespace PoriginsServer.Networking.Listeners;

public class GameListener : Listener
{
    public GameListener(GameProtocol protocol, ILogger logger, ServerConfiguration serverConfiguration) : base(
        serverConfiguration.ServerGamePort,
        protocol, logger)
    {
    }
}