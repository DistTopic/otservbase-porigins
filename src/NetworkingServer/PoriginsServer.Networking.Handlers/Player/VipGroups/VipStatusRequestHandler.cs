using System;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Creatures.Players;
using Domain.Common.Helpers;
using PoriginsServer.Networking.Packets.Outgoing;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using Serilog;

namespace PoriginsServer.Networking.Handlers.Player.VipGroups;

/// <summary>
/// Handles VIP status request packets from clients
/// </summary>
public class VipStatusRequestHandler : PacketHandler
{
    private readonly IGameServer _game;
    private readonly ILogger _logger;

    public VipStatusRequestHandler(IGameServer game, ILogger logger)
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
            // Read player ID for status request
            var playerId = message.GetUInt32();

            if (player.Vip is IVipGroupSystem vipGroupSystem)
            {
                var vipStatus = vipGroupSystem.GetVipStatus(playerId);
                if (vipStatus != null)
                {
                    // Send VIP status information
                    _logger.Debug("VIP status requested: Player {PlayerId} requested status for {VipPlayerId}", 
                        player.Id, playerId);
                    
                    // Send updated VIP status to client
                    SendVipStatus(connection, vipStatus);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error handling VIP status request from player {PlayerId}", player.Id);
        }
    }

    private void SendVipStatus(IConnection connection, IVipStatus vipStatus)
    {
        // Implementation would send VIP status packet to client
        // This is a placeholder for the actual packet sending logic
        _logger.Debug("Sending VIP status for player {VipPlayerId}", vipStatus.PlayerId);
    }
}
