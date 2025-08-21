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
/// Handles VIP configuration update packets from clients
/// </summary>
public class VipConfigurationUpdateHandler : PacketHandler
{
    private readonly IGameServer _game;
    private readonly ILogger _logger;

    public VipConfigurationUpdateHandler(IGameServer game, ILogger logger)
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
            // Read configuration update data
            var showLoginNotifications = message.GetByte() == 1;
            var showLogoutNotifications = message.GetByte() == 1;
            var enableSounds = message.GetByte() == 1;
            var enablePopups = message.GetByte() == 1;

            if (player.Vip is IVipGroupSystem vipGroupSystem)
            {
                var configuration = vipGroupSystem.Configuration;
                if (configuration != null)
                {
                    configuration.NotifyOnLogin = showLoginNotifications;
                    configuration.NotifyOnLogout = showLogoutNotifications;
                    configuration.PlaySoundOnNotification = enableSounds;
                    configuration.ShowVipInChat = enablePopups; // Using chat visibility as popup equivalent

                    var success = vipGroupSystem.UpdateConfiguration(configuration);
                    if (success)
                    {
                        _logger.Debug("VIP configuration updated: Player {PlayerId} updated VIP settings", player.Id);
                        
                        // Send confirmation or updated configuration back to client
                        SendConfigurationUpdateResponse(connection, configuration);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error handling VIP configuration update from player {PlayerId}", player.Id);
        }
    }

    private void SendConfigurationUpdateResponse(IConnection connection, IVipConfiguration configuration)
    {
        // Implementation would send VIP configuration update response packet to client
        // This is a placeholder for the actual packet sending logic
        _logger.Debug("Sending VIP configuration update response");
    }
}
