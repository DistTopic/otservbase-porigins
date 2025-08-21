using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Common.Contracts;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Creatures.Players;
using PoriginsServer.Data.Interfaces;
using PoriginsServer.Networking.Packets.Outgoing.Chat;
using PoriginsServer.Server.Common.Contracts;
using Serilog;

namespace PoriginsServer.Server.Events.Player;

public class VipGroupLoaderEventHandler : IGameEventHandler
{
    private readonly IVipGroupRepository _vipGroupRepository;
    private readonly IGameServer _gameServer;
    private readonly ILogger _logger;

    public VipGroupLoaderEventHandler(IVipGroupRepository vipGroupRepository, IGameServer gameServer, ILogger logger)
    {
        _vipGroupRepository = vipGroupRepository;
        _gameServer = gameServer;
        _logger = logger;
    }

    public async void Execute(IPlayer player)
    {
        try
        {

            if (!(player.Vip is IVipGroupSystem vipGroupSystem))
                return;

            // Ensure "No Group" (ID 1) exists for VIPs without custom groups
            await _vipGroupRepository.EnsureNoGroupExistsAsync((int)player.AccountId);

            // Load VIP groups from database
            var vipGroups = await _vipGroupRepository.GetVipGroupsByAccountIdAsync((int)player.AccountId);
            var groupsData = vipGroups.Select(g => (g.GroupId, g.GroupName, g.IconId, g.Customizable)).ToList();

            // Load groups into the system
            vipGroupSystem.LoadVipGroups(groupsData);

            // Load VIP group members from accounts_vip_list with player names
            var vipMembersWithNames = await _vipGroupRepository.GetVipListWithGroupsAndNamesAsync((int)player.AccountId);
            var membersData = vipMembersWithNames.Select(m => ((byte)m.GroupId, (uint)m.VipPlayerId)).ToList();

            // Load members into the system AND add them to the main VIP system
            vipGroupSystem.LoadVipGroupMembers(membersData);
            
            // Also load VIPs into the main VIP system so they appear in the client
            foreach (var (groupId, vipPlayerId, playerName) in vipMembersWithNames)
            {
                // Add VIP to main VIP system with player name and group
                vipGroupSystem.AddToVip((uint)vipPlayerId, playerName);
            }

            // Send VIP groups list to client (following Canary's sendVIPGroups implementation)
            if (_gameServer.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection))
            {
                var vipGroupsListPacket = new VipGroupsListPacket(vipGroupSystem.Groups, 20); // maxGroups = 20 like Canary
                connection.OutgoingPackets.Enqueue(vipGroupsListPacket);

                // Now send the VIP list with proper group associations
                var packetsSent = 0;
                foreach (var (groupId, vipPlayerId, playerName) in vipMembersWithNames)
                {
                    var isOnline = _gameServer.CreatureManager.TryGetLoggedPlayer((uint)vipPlayerId, out _);
                    
                    // Get the groups this VIP player belongs to
                    var groupIds = new List<byte>();
                    foreach (var group in vipGroupSystem.Groups.Values)
                    {
                        if (group.HasMember((uint)vipPlayerId))
                            groupIds.Add(group.Id);
                    }
                    
                    var vipStatus = isOnline ? VipStatus.Online : VipStatus.Offline;
                    var vipPacket = new PlayerAddVipPacket((uint)vipPlayerId, playerName, vipStatus, groupIds: groupIds);
                    connection.OutgoingPackets.Enqueue(vipPacket);

                    packetsSent++;
                }

                connection.Send();
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "VipGroupLoaderEventHandler: Failed to load VIP groups for player {PlayerId}", player.Id);
        }
    }
}