using PoriginsServer.Data.Interfaces;
using Domain.Common.Contracts.Creatures;
using PoriginsServer.Networking.Packets.Outgoing.Chat;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Events.Player;

public class PlayerAddToVipListEventHandler
{
    private readonly IAccountRepository accountRepository;
    private readonly IGameServer game;

    public PlayerAddToVipListEventHandler(IGameServer game, IAccountRepository accountRepository)
    {
        this.game = game;
        this.accountRepository = accountRepository;
    }

    public async void Execute(IPlayer player, uint vipPlayerId, string vipPlayerName)
    {
        if (!game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection)) return;

        await accountRepository.AddPlayerToVipList((int)player.AccountId, (int)vipPlayerId);

        var vipStatus = game.CreatureManager.TryGetLoggedPlayer(vipPlayerId, out _) 
            ? VipStatus.Online 
            : VipStatus.Offline;

        connection.OutgoingPackets.Enqueue(new PlayerAddVipPacket(vipPlayerId, vipPlayerName, vipStatus));
        connection.Send();
    }
}