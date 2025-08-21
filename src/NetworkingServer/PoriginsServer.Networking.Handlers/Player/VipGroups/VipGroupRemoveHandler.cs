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
/// Handler for removing VIP groups
/// </summary>
public class VipGroupRemoveHandler : PacketHandler
{
    private readonly IGameServer _game;
    private readonly ILogger _logger;

    public VipGroupRemoveHandler(IGameServer game, ILogger logger)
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
            var groupId = message.GetByte();

            if (player.Vip is IVipGroupSystem vipGroupSystem)
            {
                var group = vipGroupSystem.GetGroup(groupId);
                var groupName = group?.Name ?? "Unknown";
                var memberCount = group?.MemberCount ?? 0;
                
                var success = vipGroupSystem.RemoveGroup(groupId);
                if (success)
                {
                    connection.Send(new TextMessagePacket(
                        $"Group '{groupName}' removed. {memberCount} members moved to default group.", 
                        TextMessageOutgoingType.MESSAGE_STATUS_DEFAULT));
                    
                    _logger.Debug("VIP group removed: Player {PlayerId} removed group {GroupId} '{GroupName}'", 
                        player.Id, groupId, groupName);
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
            _logger.Error(ex, "Error removing VIP group for player {PlayerId}", player.Id);
            connection.Send(new TextMessagePacket("An error occurred while removing the group.", 
                TextMessageOutgoingType.MESSAGE_STATUS_DEFAULT));
        }
    }
}
