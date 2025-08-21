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
/// Handler for creating VIP groups
/// Packet: 0xDD (Extended VIP operations)
/// </summary>
public class VipGroupCreateHandler : PacketHandler
{
    private readonly IGameServer _game;
    private readonly ILogger _logger;

    public VipGroupCreateHandler(IGameServer game, ILogger logger)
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
            // Read packet data for group creation
            var groupName = message.GetString();
            var iconId = message.GetByte();

            if (player.Vip is IVipGroupSystem vipGroupSystem)
            {
                var success = vipGroupSystem.CreateGroup(groupName, iconId);
                if (success)
                {
                    // Send success response with new group data
                    SendVipGroupsList(connection, vipGroupSystem);
                    _logger.Debug("VIP group created: Player {PlayerId} created group '{GroupName}'", 
                        player.Id, groupName);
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
            _logger.Error(ex, "Error creating VIP group for player {PlayerId}", player.Id);
            connection.Send(new TextMessagePacket("An error occurred while creating the group.", 
                TextMessageOutgoingType.MESSAGE_STATUS_DEFAULT));
        }
    }

    private static void SendVipGroupsList(IConnection connection, IVipGroupSystem vipGroupSystem)
    {
        // This would send the updated VIP groups list to the client
        // Implementation depends on the specific packet format
        // For now, we'll send a simple confirmation message
        var groupCount = vipGroupSystem.Groups.Count;
        connection.Send(new TextMessagePacket($"Group created successfully. You now have {groupCount} VIP groups.", 
            TextMessageOutgoingType.MESSAGE_STATUS_DEFAULT));
    }
}
