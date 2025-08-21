using System;
using System.Collections.Generic;
using System.Linq;
using PoriginsServer.Data.Interfaces;
using PoriginsServer.Networking.Packets.Incoming.Chat;
using PoriginsServer.Networking.Packets.Outgoing.Chat;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Tasks;
using Serilog;

namespace PoriginsServer.Networking.Handlers.Chat;

public class PlayerRemoveVipHandler : PacketHandler
{
    private readonly IAccountRepository _accountRepository;
    private readonly IVipGroupRepository _vipGroupRepository;
    private readonly IGameServer _game;
    private readonly ILogger _logger;

    public PlayerRemoveVipHandler(IGameServer game, IAccountRepository accountRepository, IVipGroupRepository vipGroupRepository, ILogger logger)
    {
        _game = game;
        _accountRepository = accountRepository;
        _vipGroupRepository = vipGroupRepository;
        _logger = logger;
    }

    public override async void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        if (!_game.CreatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        var removeVipPacket = new RemoveVipPacket(message);
        
        _logger.Information("VIP removal request - Player: {PlayerId}, VipPlayerId: {VipPlayerId}", 
            player.Id, removeVipPacket.PlayerId);

        try
        {
            // Remove from memory first (following ForgottenServer logic)
            var wasRemoved = player.Vip.RemoveFromVip(removeVipPacket.PlayerId);
            
            if (wasRemoved)
            {
                _logger.Information("VIP {VipPlayerId} removed from memory for player {PlayerId}", 
                    removeVipPacket.PlayerId, player.Id);
                
                // Then remove from database (following Canary logic)
                await _accountRepository.RemoveFromVipList((int)player.AccountId, (int)removeVipPacket.PlayerId);
                _logger.Information("VIP {VipPlayerId} removed from database for player {PlayerId}", 
                    removeVipPacket.PlayerId, player.Id);
                
                // Reload VIP list from database to update client with groups and names
                // This ensures client gets the updated list after removal
                _game.Dispatcher.AddEvent(new Event(async () =>
                {
                    try
                    {
                        // Get the updated VIP list with groups and names from database after removal
                        var vipListFromDb = await _vipGroupRepository.GetVipListWithGroupsAndNamesAsync((int)player.AccountId);
                        
                        _logger.Information("Fetched {VipCount} VIPs with groups from database for player {PlayerId} after removal", 
                            vipListFromDb.Count(), player.Id);
                        
                        // Convert to the format expected by LoadVipList (groupId, vipPlayerId, playerName) -> (uint, string)
                        var vipsWithNames = vipListFromDb.Select(vip => ((uint)vip.VipPlayerId, vip.PlayerName ?? $"Player_{vip.VipPlayerId}")).ToList();
                        
                        // Reload the VIP list which will trigger all the event handlers and update client
                        player.Vip.LoadVipList(vipsWithNames);
                        
                        _logger.Information("VIP list reloaded from database for player {PlayerId} after removing VIP {VipPlayerId} - remaining VIPs: {VipCount}", 
                            player.Id, removeVipPacket.PlayerId, vipsWithNames.Count);
                    }
                    catch (Exception ex)
                    {
                        _logger.Error(ex, "Error reloading VIP list with groups from database for player {PlayerId} after VIP removal", player.Id);
                    }
                }));
                
                _logger.Information("VIP {VipPlayerId} successfully removed for player {PlayerId} - removal process complete", 
                    removeVipPacket.PlayerId, player.Id);
            }
            else
            {
                _logger.Warning("VIP {VipPlayerId} was not found in memory for player {PlayerId} - may have been moved to a group instead of removed", 
                    removeVipPacket.PlayerId, player.Id);
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error removing VIP {VipPlayerId} for player {PlayerId}", 
                removeVipPacket.PlayerId, player.Id);
        }
    }
}