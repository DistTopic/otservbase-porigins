using System;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Creatures.Players;
using Domain.Common.Helpers;
using PoriginsServer.Data.Interfaces;
using PoriginsServer.Networking.Packets.Outgoing;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using Serilog;

namespace PoriginsServer.Networking.Handlers.Player.VipGroups;

/// <summary>
/// Handler for moving VIP players between groups
/// </summary>
public class VipPlayerMoveToGroupHandler : PacketHandler
{
    private readonly IGameServer _game;
    private readonly ILogger _logger;
    private readonly IAccountRepository _accountRepository;

    public VipPlayerMoveToGroupHandler(IGameServer game, ILogger logger, IAccountRepository accountRepository)
    {
        _game = game;
        _logger = logger;
        _accountRepository = accountRepository;
    }

    public override async void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        if (Guard.AnyNull(connection, message)) return;

        if (!_game.CreatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        try
        {
            var playerId = message.GetUInt32();
            var targetGroupId = message.GetByte();

            _logger.Information("DEBUG: VipPlayerMoveToGroupHandler - Player: {PlayerId}, VipPlayerId: {VipPlayerId}, TargetGroupId: {TargetGroupId}", 
                player.Id, playerId, targetGroupId);

            if (player.Vip is IVipGroupSystem vipGroupSystem)
            {
                var targetGroup = vipGroupSystem.GetGroup(targetGroupId);
                var targetGroupName = targetGroup?.Name ?? "Unknown";
                
                var success = vipGroupSystem.MovePlayerToGroup(playerId, targetGroupId);
                if (success)
                {
                    try
                    {
                        // Persist the group change to the database
                        await _accountRepository.UpdateVipGroup((int)player.AccountId, (int)playerId, targetGroupId);
                        
                        // Try to get the player name for better feedback
                        var playerName = "Unknown";
                        if (_game.CreatureManager.TryGetPlayer(playerId, out var vipPlayer))
                        {
                            playerName = vipPlayer.Name;
                        }
                        
                        connection.Send(new TextMessagePacket(
                            $"Player '{playerName}' moved to group '{targetGroupName}'.", 
                            TextMessageOutgoingType.MESSAGE_STATUS_DEFAULT));
                        
                        _logger.Information("VIP player moved successfully: Player {PlayerId} moved VIP {VipId} to group {GroupId} ({GroupName})", 
                            player.Id, playerId, targetGroupId, targetGroupName);
                    }
                    catch (Exception dbEx)
                    {
                        _logger.Error(dbEx, "Failed to persist VIP group change to database for player {PlayerId}, VIP {VipPlayerId}, group {GroupId}", 
                            player.Id, playerId, targetGroupId);
                        
                        connection.Send(new TextMessagePacket("Move successful in memory but failed to save to database.", 
                            TextMessageOutgoingType.MESSAGE_STATUS_DEFAULT));
                    }
                }
                else
                {
                    _logger.Warning("Failed to move VIP player {VipPlayerId} to group {GroupId} for player {PlayerId}", 
                        playerId, targetGroupId, player.Id);
                    
                    connection.Send(new TextMessagePacket("Failed to move player to group.", 
                        TextMessageOutgoingType.MESSAGE_STATUS_DEFAULT));
                }
                // Error messages are handled by the VipGroupSystem
            }
            else
            {
                connection.Send(new TextMessagePacket("VIP groups are not supported.", 
                    TextMessageOutgoingType.MESSAGE_STATUS_DEFAULT));
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error moving VIP player to group for player {PlayerId}", player.Id);
            connection.Send(new TextMessagePacket("An error occurred while moving the player.", 
                TextMessageOutgoingType.MESSAGE_STATUS_DEFAULT));
        }
    }
}
