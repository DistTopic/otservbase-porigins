using Domain.Common.Contracts.Creatures;
using Domain.Common.Helpers;
using PoriginsServer.Networking.Packets.Outgoing.Chat;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Events.Player;

public class PlayerChangedOnlineStatusEventHandler : IEventHandler
{
    private readonly IGameServer game;

    public PlayerChangedOnlineStatusEventHandler(IGameServer game)
    {
        this.game = game;
    }

    public void Execute(IPlayer player, bool online)
    {
        if (player.IsNull()) return;

        if (!game.CreatureManager.GetPlayerConnection(player.CreatureId, out _)) return;

        foreach (var loggedPlayer in game.CreatureManager.GetAllLoggedPlayers())
        {
            if (!loggedPlayer.Vip.HasInVipList(player.Id)) continue;
            if (!game.CreatureManager.GetPlayerConnection(loggedPlayer.CreatureId, out var friendConnection))
                continue;

            var vipStatus = online ? VipStatus.Online : VipStatus.Offline;
            friendConnection.OutgoingPackets.Enqueue(new PlayerUpdateVipStatusPacket(player.Id, vipStatus));
            friendConnection.Send();
        }
    }
}