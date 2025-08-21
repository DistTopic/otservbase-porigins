using Domain.Common.Contracts.Creatures;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Commands;

namespace PoriginsServer.Server.Commands.Player;

public class PlayerLogOutCommand : ICommand
{
    private readonly IGameServer game;

    public PlayerLogOutCommand(IGameServer game)
    {
        this.game = game;
    }

    public void Execute(IPlayer player, bool forced = false)
    {
        if (!player.Logout(forced) && !forced) return;

        game.CreatureManager.RemovePlayer(player);
    }
}