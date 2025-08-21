using Domain.Common.Helpers;
using Domain.SafeTrade;
using Domain.SafeTrade.Request;
using PoriginsServer.Networking.Packets.Outgoing;
using PoriginsServer.Networking.Packets.Outgoing.Trade;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Configurations;

namespace PoriginsServer.Server.Events.Player.Trade;

public class TradeRequestedEventHandler : IEventHandler
{
    private readonly ClientConfiguration _clientConfiguration;
    private readonly IGameServer _gameServer;

    public TradeRequestedEventHandler(IGameServer gameServer, ClientConfiguration clientConfiguration)
    {
        _gameServer = gameServer;
        _clientConfiguration = clientConfiguration;
    }

    public void Execute(TradeRequest tradeRequest)
    {
        if (Guard.AnyNull(tradeRequest, tradeRequest.PlayerRequesting, tradeRequest.PlayerRequested)) return;

        _gameServer.CreatureManager.GetPlayerConnection(tradeRequest.PlayerRequesting.CreatureId,
            out var playerRequestingConnection);
        _gameServer.CreatureManager.GetPlayerConnection(tradeRequest.PlayerRequested.CreatureId,
            out var playerRequestedConnection);

        playerRequestingConnection.OutgoingPackets.Enqueue(new TradeRequestPacket(tradeRequest.PlayerRequesting.Name,
            tradeRequest.Items)
        {
            ShowItemDescription = playerRequestingConnection.OtcV8Version > 0 &&
                                  _clientConfiguration.OtcV8.GameItemTooltip
        });

        SendTradeMessage(tradeRequest, playerRequestedConnection);

        SendAcknowledgeTradeToBothPlayers(tradeRequest, playerRequestingConnection, playerRequestedConnection);

        playerRequestingConnection.Send();
        playerRequestedConnection.Send();
    }

    private static void SendTradeMessage(TradeRequest tradeRequest, IConnection playerRequestedConnection)
    {
        if (tradeRequest.PlayerAcknowledgedTrade) return;

        var message = $"{tradeRequest.PlayerRequested.Name} wants to trade with you.";
        playerRequestedConnection.OutgoingPackets.Enqueue(new TextMessagePacket(message,
            TextMessageOutgoingType.Small));
    }

    private void SendAcknowledgeTradeToBothPlayers(TradeRequest tradeRequest,
        IConnection playerRequestingConnection,
        IConnection playerRequestedConnection)
    {
        if (!tradeRequest.PlayerAcknowledgedTrade) return;

        var items = SafeTradeSystem.GetTradedItems(tradeRequest.PlayerRequested);

        playerRequestingConnection.OutgoingPackets.Enqueue(new TradeRequestPacket(tradeRequest.PlayerRequested.Name,
            items, true)
        {
            ShowItemDescription = playerRequestingConnection.OtcV8Version > 0 &&
                                  _clientConfiguration.OtcV8.GameItemTooltip
        });

        playerRequestedConnection.OutgoingPackets.Enqueue(new TradeRequestPacket(tradeRequest.PlayerRequesting.Name,
            tradeRequest.Items, true)
        {
            ShowItemDescription =
                playerRequestedConnection.OtcV8Version > 0 && _clientConfiguration.OtcV8.GameItemTooltip
        });
    }
}