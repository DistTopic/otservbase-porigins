using System;
using System.Linq;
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
/// Handles VIP player description update packets from clients.
/// This handler is specifically for EditVip packets (0xDD) which only update VIP descriptions,
/// never remove VIPs from the list. For VIP removal, use RemoveVip packets (0xDE).
/// </summary>
public class VipDescriptionUpdateHandler : PacketHandler
{
    private readonly IGameServer _game;
    private readonly ILogger _logger;
    private readonly IAccountRepository _accountRepository;

    public VipDescriptionUpdateHandler(IGameServer game, ILogger logger, IAccountRepository accountRepository)
    {
        _game = game;
        _logger = logger;
        _accountRepository = accountRepository;
    }

    public override async void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        if (Guard.AnyNull(connection, message)) return;

        if (!_game.CreatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        _logger.Information("DEBUG: VipDescriptionUpdateHandler called - Player: {PlayerId}, Message Length: {Length}, BytesRead: {BytesRead}", 
            player.Id, message.Length, message.BytesRead);

        try
        {
            // Read VIP player ID 
            var vipPlayerId = message.GetUInt32();
            _logger.Information("DEBUG: VipDescriptionUpdateHandler - VIP Player ID: {VipPlayerId}", vipPlayerId);
            
            // Read the description - EditVip packet should always have a description field (even if empty)
            string newDescription = "";
            
            try
            {
                // Try to read description from the packet
                int remainingBytes = message.Length - message.BytesRead;
                _logger.Information("DEBUG: VipDescriptionUpdateHandler - Remaining bytes: {RemainingBytes}", remainingBytes);
                
                if (remainingBytes > 0)
                {
                    newDescription = message.GetString() ?? "";
                }
                
                _logger.Information("VipDescriptionUpdateHandler: Description update for player {VipPlayerId}, description: '{Description}'", 
                    vipPlayerId, newDescription);
            }
            catch (Exception ex)
            {
                // If we can't read a string, use empty description
                _logger.Debug(ex, "VipDescriptionUpdateHandler: Could not read description, using empty string for player {VipPlayerId}", vipPlayerId);
                newDescription = "";
            }

            if (player.Vip is IVipGroupSystem vipGroupSystem)
            {
                // Check if VIP exists in the system
                if (!vipGroupSystem.VipStatuses.ContainsKey(vipPlayerId))
                {
                    _logger.Warning("VIP player {VipPlayerId} not found in VIP list for player {PlayerId}", 
                        vipPlayerId, player.Id);
                    return;
                }

                // Update VIP description (EditVip should never remove the VIP, only update description)
                var success = vipGroupSystem.SetVipDescription(vipPlayerId, newDescription);
                if (success)
                {
                    // Persist the description update to the database
                    await _accountRepository.UpdateVipDescription((int)player.AccountId, (int)vipPlayerId, newDescription);
                    
                    _logger.Debug("VIP description updated: Player {PlayerId} updated description for VIP {VipPlayerId} to '{Description}'", 
                        player.Id, vipPlayerId, newDescription);
                    
                    // Send confirmation back to client
                    SendDescriptionUpdateResponse(connection, vipPlayerId, newDescription);
                }
                else
                {
                    _logger.Warning("VIP description update failed for VIP player: {VipPlayerId}", vipPlayerId);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error handling VIP description update from player {PlayerId}", player.Id);
        }
    }

    private void SendDescriptionUpdateResponse(IConnection connection, uint vipPlayerId, string description)
    {
        // Implementation would send VIP description update response packet to client
        // This is a placeholder for the actual packet sending logic
        _logger.Debug("Sending VIP description update response for player {VipPlayerId}", vipPlayerId);
    }
}
