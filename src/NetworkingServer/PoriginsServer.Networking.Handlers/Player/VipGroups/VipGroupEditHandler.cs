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
/// Handler for editing VIP groups
/// </summary>
public class VipGroupEditHandler : PacketHandler
{
    private readonly IGameServer _game;
    private readonly ILogger _logger;

    public VipGroupEditHandler(IGameServer game, ILogger logger)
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
            var newName = message.GetString();
            var newIconId = message.GetByte();

            if (player.Vip is IVipGroupSystem vipGroupSystem)
            {
                var success = vipGroupSystem.EditGroup(groupId, newName, newIconId);
                if (success)
                {
                    connection.Send(new TextMessagePacket($"Group '{newName}' updated successfully.", 
                        TextMessageOutgoingType.MESSAGE_STATUS_DEFAULT));
                    
                    _logger.Debug("VIP group edited: Player {PlayerId} edited group {GroupId} to '{NewName}'", 
                        player.Id, groupId, newName);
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
            _logger.Error(ex, "Error editing VIP group for player {PlayerId}", player.Id);
            connection.Send(new TextMessagePacket("An error occurred while editing the group.", 
                TextMessageOutgoingType.MESSAGE_STATUS_DEFAULT));
        }
    }
}
