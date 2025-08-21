using PoriginsServer.Networking.Protocols;
using PoriginsServer.Server.Configurations;
using Serilog;

namespace PoriginsServer.Networking.Listeners;

public class LoginListener : Listener
{
    public LoginListener(LoginProtocol protocol, ILogger logger, ServerConfiguration serverConfiguration)
        : base(serverConfiguration.ServerLoginPort, protocol, logger)
    {
    }
}