using System;
using Domain.Common.Contracts;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Creatures.Players;
using PoriginsServer.Data.Interfaces;
using PoriginsServer.Networking.Packets.Outgoing.Chat;
using PoriginsServer.Server.Common.Contracts;
using Serilog;

namespace PoriginsServer.Server.Events.Player;

public class VipGroupCreatedEventHandler : IGameEventHandler
{
    private readonly IGameServer _game;
    private readonly IVipGroupRepository _vipGroupRepository;
    private readonly ILogger _logger;

    public VipGroupCreatedEventHandler(IGameServer game, IVipGroupRepository vipGroupRepository, ILogger logger)
    {
        _game = game;
        _vipGroupRepository = vipGroupRepository;
        _logger = logger;
    }

    public async void Execute(IPlayer player, IVipGroup group)
    {
        try
        {
            _logger.Information("VipGroupCreatedEventHandler: Saving group {GroupName} (ID: {GroupId}) for player {PlayerId}", 
                group.Name, group.Id, player.Id);

            var savedGroup = await _vipGroupRepository.CreateVipGroupAsync(
                (int)player.AccountId, 
                group.Id, 
                group.Name, 
                group.IconId, 
                group.IsCustomizable);

            _logger.Information("VipGroupCreatedEventHandler: Group {GroupName} saved to database with ID {DatabaseId}", 
                group.Name, savedGroup.Id);

            // Send updated VIP groups list to client
            if (_game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection))
            {
                if (player.Vip is IVipGroupSystem vipGroupSystem)
                {
                    var packet = new VipGroupsListPacket(vipGroupSystem.Groups, vipGroupSystem.MaxGroups);
                    connection.Send(packet);
                    
                    _logger.Information("VipGroupCreatedEventHandler: Sent updated VIP groups list to player {PlayerId}", player.Id);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "VipGroupCreatedEventHandler: Failed to save group {GroupName} for player {PlayerId}", 
                group.Name, player.Id);
        }
    }
}
