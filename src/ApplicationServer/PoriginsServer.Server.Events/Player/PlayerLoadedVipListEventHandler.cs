using System.Collections.Generic;
using System.Linq;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Creatures.Players;
using PoriginsServer.Networking.Packets.Outgoing.Chat;
using PoriginsServer.Server.Common.Contracts;
using Serilog;

namespace PoriginsServer.Server.Events.Player;

public class PlayerLoadedVipListEventHandler
{
    private readonly IGameServer game;
    private readonly ILogger _logger;

    public PlayerLoadedVipListEventHandler(IGameServer game, ILogger logger = null)
    {
        this.game = game;
        _logger = logger ?? Log.Logger;
    }

    public void Execute(IPlayer player, IEnumerable<(uint, string)> vipList)
    {
        if (!game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection)) 
            return;

        // Get player's VIP group system to check group memberships
        var vipGroupSystem = player.Vip as IVipGroupSystem;

        var vipArray = vipList.ToArray();

        var packetsSent = 0;
        foreach (var (playerId, playerName) in vipArray)
        {
            var isOnline = game.CreatureManager.TryGetLoggedPlayer(playerId, out _);
            
            // Get the groups this VIP player belongs to
            var groupIds = new List<byte>();
            if (vipGroupSystem != null)
            {
                foreach (var group in vipGroupSystem.Groups.Values)
                {
                    if (group.HasMember(playerId))
                        groupIds.Add(group.Id);
                }
            }
            
            var vipStatus = isOnline ? VipStatus.Online : VipStatus.Offline;
            var packet = new PlayerAddVipPacket(playerId, playerName, vipStatus, groupIds: groupIds);
            connection.OutgoingPackets.Enqueue(packet);
            packetsSent++;
        }

        connection.Send();
    }
}