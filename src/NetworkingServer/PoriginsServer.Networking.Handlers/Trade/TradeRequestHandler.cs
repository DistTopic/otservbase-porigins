using PoriginsServer.Networking.Packets.Incoming.Trade;
using PoriginsServer.Server.Commands.Trade;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Common.Contracts.Tasks;
using PoriginsServer.Server.Tasks;

namespace PoriginsServer.Networking.Handlers.Trade;

public class TradeRequestHandler : PacketHandler
{
    private readonly IGameCreatureManager _creatureManager;
    private readonly IDispatcher _dispatcher;
    private readonly TradeRequestCommand _tradeRequestCommand;

    public TradeRequestHandler(TradeRequestCommand tradeRequestCommand, IGameCreatureManager creatureManager,
        IDispatcher dispatcher)
    {
        _tradeRequestCommand = tradeRequestCommand;
        _creatureManager = creatureManager;
        _dispatcher = dispatcher;
    }

    public override void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        var tradeRequestPacket = new TradeRequestPacket(message);
        if (!_creatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        if (player is null) return;

        _dispatcher.AddEvent(new Event(2000,
            () => _tradeRequestCommand.RequestTrade(player, tradeRequestPacket)));
    }
}