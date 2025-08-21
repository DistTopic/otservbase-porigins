using System;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Creatures.Players;
using PoriginsServer.Networking.Packets.Outgoing;
using PoriginsServer.Networking.Packets.Outgoing.Chat;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Common.Contracts.Network.Enums;
using Serilog;

namespace PoriginsServer.Networking.Handlers.Player.VipGroups;

/// <summary>
/// Handles VIP Group actions following Canary's implementation
/// Packet 0xDF with sub-actions: 0x01 (create), 0x02 (edit), 0x03 (remove)
/// </summary>
public class VipGroupActionsHandler : PacketHandler
{
    private readonly IGameServer _game;
    private readonly ILogger _logger;

    public VipGroupActionsHandler(IGameServer game, ILogger logger)
    {
        _game = game;
        _logger = logger;
    }

    public override void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        if (!_game.CreatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        _logger.Information("VipGroupActionsHandler: Processing packet from player {PlayerId} ({PlayerName})", 
            player.Id, player.Name);

        try
        {
            var action = message.GetByte(); // Get the sub-action
            _logger.Information("VipGroupActionsHandler: Action byte = {Action}", action);

            switch (action)
            {
                case 0x01: // Create group
                    HandleCreateGroup(message, player, connection);
                    break;
                case 0x02: // Edit group
                    HandleEditGroup(message, player, connection);
                    break;
                case 0x03: // Remove group
                    HandleRemoveGroup(message, player, connection);
                    break;
                default:
                    _logger.Warning("Unknown VIP group action: {Action} from player {PlayerId}", action, player.Id);
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error handling VIP group action for player {PlayerId}", player.Id);
        }
    }

    private void HandleCreateGroup(IReadOnlyNetworkMessage message, IPlayer player, IConnection connection)
    {
        var groupName = message.GetString();
        _logger.Information("VipGroupActionsHandler: Creating group with name: {GroupName}", groupName);
        
        if (player.Vip is IVipGroupSystem vipGroupSystem)
        {
            _logger.Information("VipGroupActionsHandler: Player has VipGroupSystem, attempting to create group");
            var success = vipGroupSystem.CreateGroup(groupName);
            
            if (success)
            {
                _logger.Information("VipGroupActionsHandler: Group created successfully, sending VIP groups list");
                SendVipGroups(connection, vipGroupSystem);
                _logger.Information("Player {PlayerId} ({PlayerName}) created VIP group: {GroupName}", 
                    player.Id, player.Name, groupName);
            }
            else
            {
                _logger.Warning("VipGroupActionsHandler: Failed to create group {GroupName}", groupName);
                connection.Send(new TextMessagePacket("Failed to create VIP group. Check if name already exists or you have reached the limit.", 
                    TextMessageOutgoingType.Small));
            }
        }
        else
        {
            _logger.Warning("VipGroupActionsHandler: Player does not have VipGroupSystem");
        }
    }

    private void HandleEditGroup(IReadOnlyNetworkMessage message, IPlayer player, IConnection connection)
    {
        var groupId = message.GetByte();
        var newGroupName = message.GetString();
        var newIconId = message.GetByte(); // Read the icon ID
        
        if (player.Vip is IVipGroupSystem vipGroupSystem)
        {
            var success = vipGroupSystem.EditGroup(groupId, newGroupName, newIconId);
            
            if (success)
            {
                SendVipGroups(connection, vipGroupSystem);
                _logger.Information("Player {PlayerId} ({PlayerName}) edited VIP group {GroupId} to: {GroupName}", 
                    player.Id, player.Name, groupId, newGroupName);
            }
            else
            {
                connection.Send(new TextMessagePacket("Failed to edit VIP group. Check if name already exists.", 
                    TextMessageOutgoingType.Small));
            }
        }
    }

    private void HandleRemoveGroup(IReadOnlyNetworkMessage message, IPlayer player, IConnection connection)
    {
        var groupId = message.GetByte();
        
        if (player.Vip is IVipGroupSystem vipGroupSystem)
        {
            var success = vipGroupSystem.RemoveGroup(groupId);
            
            if (success)
            {
                SendVipGroups(connection, vipGroupSystem);
                _logger.Information("Player {PlayerId} ({PlayerName}) removed VIP group {GroupId}", 
                    player.Id, player.Name, groupId);
            }
            else
            {
                connection.Send(new TextMessagePacket("Failed to remove VIP group.", 
                    TextMessageOutgoingType.Small));
            }
        }
    }

    private void SendVipGroups(IConnection connection, IVipGroupSystem vipGroupSystem)
    {
        _logger.Information("VipGroupActionsHandler: Sending VIP groups to client. Groups count: {Count}", 
            vipGroupSystem.Groups.Count);
        
        // Send VIP groups packet (0xD4) like Canary does
        var packet = new VipGroupsListPacket(vipGroupSystem.Groups, vipGroupSystem.MaxGroups);
        connection.Send(packet);
        
        _logger.Information("VipGroupActionsHandler: VIP groups packet sent successfully");
    }
}
