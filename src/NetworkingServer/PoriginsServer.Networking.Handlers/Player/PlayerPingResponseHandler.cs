using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Tasks;
using System;

namespace PoriginsServer.Networking.Handlers.Player;

public sealed class PlayerPingResponseHandler : PacketHandler
{
    private readonly IGameServer _game;

    public PlayerPingResponseHandler(IGameServer game)
    {
        _game = game;
    }

    public override void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        _game.Dispatcher.AddEvent(new Event(() => connection.LastPingResponse = DateTime.Now.Ticks));
    }
}