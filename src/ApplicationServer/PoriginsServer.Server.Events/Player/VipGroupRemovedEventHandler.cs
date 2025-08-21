using System;
using Domain.Common.Contracts;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Creatures.Players;
using PoriginsServer.Data.Interfaces;
using PoriginsServer.Networking.Packets.Outgoing.Chat;
using PoriginsServer.Server.Common.Contracts;
using Serilog;

namespace PoriginsServer.Server.Events.Player;

public class VipGroupRemovedEventHandler : IGameEventHandler
{
    private readonly IGameServer _game;
    private readonly IVipGroupRepository _vipGroupRepository;
    private readonly ILogger _logger;

    public VipGroupRemovedEventHandler(IGameServer game, IVipGroupRepository vipGroupRepository, ILogger logger)
    {
        _game = game;
        _vipGroupRepository = vipGroupRepository;
        _logger = logger;
    }

    public async void Execute(IPlayer player, byte groupId)
    {
        try
        {
            _logger.Information("VipGroupRemovedEventHandler: Removing group {GroupId} for player {PlayerId}", 
                groupId, player.Id);

            var success = await _vipGroupRepository.RemoveVipGroupAsync((int)player.AccountId, groupId);

            if (success)
            {
                _logger.Information("VipGroupRemovedEventHandler: Group {GroupId} removed from database", groupId);

                // Send updated VIP groups list to client
                if (_game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection))
                {
                    if (player.Vip is IVipGroupSystem vipGroupSystem)
                    {
                        var packet = new VipGroupsListPacket(vipGroupSystem.Groups, vipGroupSystem.MaxGroups);
                        connection.Send(packet);
                        
                        _logger.Information("VipGroupRemovedEventHandler: Sent updated VIP groups list to player {PlayerId}", player.Id);
                    }
                }
            }
            else
            {
                _logger.Warning("VipGroupRemovedEventHandler: Failed to remove group {GroupId} for player {PlayerId}", 
                    groupId, player.Id);
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "VipGroupRemovedEventHandler: Failed to remove group {GroupId} for player {PlayerId}", 
                groupId, player.Id);
        }
    }
}
