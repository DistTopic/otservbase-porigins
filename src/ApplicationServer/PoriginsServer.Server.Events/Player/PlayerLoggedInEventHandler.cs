using PoriginsServer.Data.Interfaces;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Helpers;
using PoriginsServer.Server.Common.Contracts;
using Domain.Events.Player;

namespace PoriginsServer.Server.Events.Player;

public class PlayerLoggedInEventHandler : IEventHandler
{
    private readonly IPlayerRepository _playerRepository;

    public PlayerLoggedInEventHandler(IPlayerRepository playerRepository)
    {
        _playerRepository = playerRepository;
    }

    public async void Execute(IWalkableCreature creature)
    {
        if (creature.IsNull()) return;

        if (creature is not IPlayer player) return;

        await _playerRepository.UpdatePlayerOnlineStatus(player.Id, true);
        
        // Verificar e corrigir pokeballs órfãs após o login
        Domain.Events.Player.PlayerLoggedInEventHandler.HandlePlayerLoggedIn(player);
    }
}