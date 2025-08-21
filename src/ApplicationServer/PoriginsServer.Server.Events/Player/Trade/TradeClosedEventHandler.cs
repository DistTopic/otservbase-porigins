using Domain.SafeTrade.Request;
using PoriginsServer.Networking.Packets.Outgoing.Trade;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Server.Events.Player.Trade;

public class TradeClosedEventHandler : IEventHandler
{
    private readonly IGameServer _gameServer;

    public TradeClosedEventHandler(IGameServer gameServer)
    {
        _gameServer = gameServer;
    }

    public void Execute(TradeRequest tradeRequest)
    {
        _gameServer.CreatureManager.GetPlayerConnection(tradeRequest.PlayerRequesting.CreatureId,
            out var firstPlayerConnection);
        _gameServer.CreatureManager.GetPlayerConnection(tradeRequest.PlayerRequested.CreatureId,
            out var secondPlayerConnection);

        SendTradeClosePacket(firstPlayerConnection, secondPlayerConnection);

        firstPlayerConnection?.Send();
        secondPlayerConnection?.Send();
    }

    private static void SendTradeClosePacket(IConnection firstPlayerConnection, IConnection secondPlayerConnection)
    {
        firstPlayerConnection?.OutgoingPackets.Enqueue(new TradeClosePacket());
        secondPlayerConnection?.OutgoingPackets.Enqueue(new TradeClosePacket());
    }
}