using System;
using Domain.Common.Contracts;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Creatures.Players;
using PoriginsServer.Data.Interfaces;
using PoriginsServer.Networking.Packets.Outgoing.Chat;
using PoriginsServer.Server.Common.Contracts;
using Serilog;

namespace PoriginsServer.Server.Events.Player;

public class VipGroupEditedEventHandler : IGameEventHandler
{
    private readonly IGameServer _game;
    private readonly IVipGroupRepository _vipGroupRepository;
    private readonly ILogger _logger;

    public VipGroupEditedEventHandler(IGameServer game, IVipGroupRepository vipGroupRepository, ILogger logger)
    {
        _game = game;
        _vipGroupRepository = vipGroupRepository;
        _logger = logger;
    }

    public async void Execute(IPlayer player, IVipGroup group)
    {
        try
        {
            _logger.Information("VipGroupEditedEventHandler: Updating group {GroupName} (ID: {GroupId}) for player {PlayerId}", 
                group.Name, group.Id, player.Id);

            var success = await _vipGroupRepository.UpdateVipGroupAsync(
                (int)player.AccountId, 
                group.Id, 
                group.Name, 
                group.IconId);

            if (success)
            {
                _logger.Information("VipGroupEditedEventHandler: Group {GroupName} updated in database", group.Name);

                // Send updated VIP groups list to client
                if (_game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection))
                {
                    if (player.Vip is IVipGroupSystem vipGroupSystem)
                    {
                        var packet = new VipGroupsListPacket(vipGroupSystem.Groups, vipGroupSystem.MaxGroups);
                        connection.Send(packet);
                        
                        _logger.Information("VipGroupEditedEventHandler: Sent updated VIP groups list to player {PlayerId}", player.Id);
                    }
                }
            }
            else
            {
                _logger.Warning("VipGroupEditedEventHandler: Failed to update group {GroupName} for player {PlayerId}", 
                    group.Name, player.Id);
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "VipGroupEditedEventHandler: Failed to update group {GroupName} for player {PlayerId}", 
                group.Name, player.Id);
        }
    }
}
