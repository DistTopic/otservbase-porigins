using System;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Creatures.Players;
using PoriginsServer.Networking.Packets.Outgoing.Chat;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using Serilog;

namespace PoriginsServer.Networking.Handlers.Player.VipGroups;

/// <summary>
/// Handles VIP Groups list request (packet 0x5B)
/// This is when client requests the list of available VIP groups
/// </summary>
public class VipGroupsListRequestHandler : PacketHandler
{
    private readonly IGameServer _game;
    private readonly ILogger _logger;

    public VipGroupsListRequestHandler(IGameServer game, ILogger logger)
    {
        _game = game;
        _logger = logger;
    }

    public override void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        if (!_game.CreatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        _logger.Information("VipGroupsListRequestHandler: Processing VIP groups list request from player {PlayerId} ({PlayerName})", 
            player.Id, player.Name);

        try
        {
            if (player.Vip is IVipGroupSystem vipGroupSystem)
            {
                _logger.Information("VipGroupsListRequestHandler: Sending VIP groups list. Groups count: {Count}", 
                    vipGroupSystem.Groups.Count);
                
                // Send VIP groups list packet (0xD4) like Canary's sendVIPGroups
                var packet = new VipGroupsListPacket(vipGroupSystem.Groups, vipGroupSystem.MaxGroups);
                connection.Send(packet);
                
                _logger.Information("VipGroupsListRequestHandler: VIP groups list sent successfully to player {PlayerId}", player.Id);
            }
            else
            {
                _logger.Warning("VipGroupsListRequestHandler: Player {PlayerId} does not have VipGroupSystem", player.Id);
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "VipGroupsListRequestHandler: Error sending VIP groups list to player {PlayerId}", player.Id);
        }
    }
}
