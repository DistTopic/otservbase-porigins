using System;
using Domain.Common.Helpers;
using PoriginsServer.Networking.Packets.Outgoing;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using Serilog;

namespace PoriginsServer.Networking.Handlers.Reports;

/// <summary>
/// Handles bug tracker/quest line tracker packets (0x5B)
/// This packet is commonly sent by clients for debugging or quest tracking purposes
/// </summary>
public class BugTrackerHandler : PacketHandler
{
    private readonly IGameServer _game;
    private readonly ILogger _logger;

    public BugTrackerHandler(IGameServer game, ILogger logger)
    {
        _game = game;
        _logger = logger;
    }

    public override void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        if (Guard.AnyNull(connection, message)) return;

        if (!_game.CreatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        try
        {
            // This packet (0x5B = 91) is often used for client-side debugging, quest tracking, or VIP groups interactions
            // The exact format depends on the client implementation
            // For now, we'll just log it and send a simple acknowledgment
            
            _logger.Information("BugTrackerHandler: Bug tracker packet (0x5B/91) received from player {PlayerId} ({PlayerName})", 
                player.Id, player.Name);

            // Log the raw packet data for debugging
            var remainingBytes = message.Length - message.BytesRead;
            _logger.Information("BugTrackerHandler: Packet has {RemainingBytes} remaining bytes", remainingBytes);

            // Some clients expect a response to prevent errors
            // Send a simple acknowledgment packet if needed
            // connection.Send(new TextMessagePacket("Debug information logged.", 
            //     TextMessageOutgoingType.Small));
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error handling bug tracker packet from player {PlayerId}", player.Id);
        }
    }
}
