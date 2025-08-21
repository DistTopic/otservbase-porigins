using PoriginsServer.Networking.Handlers;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Protocols;

public class LoginProtocol : Protocol
{
    private readonly PacketHandlerRouter _packetHandlerRouter;

    public LoginProtocol(PacketHandlerRouter packetHandlerRouter)
    {
        _packetHandlerRouter = packetHandlerRouter;
    }

    public override bool KeepConnectionOpen => false;

    public override void ProcessMessage(object sender, IConnectionEventArgs args)
    {
        var handler = _packetHandlerRouter.Create(args.Connection);
        handler?.HandleMessage(args.Connection.InMessage, args.Connection);
    }

    public override string ToString()
    {
        return "Login Protocol";
    }
}