using Domain.Common.Contracts.Creatures;

namespace PoriginsServer.Server.Routines.Creatures.Player;

public static class PlayerRecoveryRoutine
{
    public static void Execute(IPlayer player)
    {
        if (player.IsDead) return;
        if (!player.Recovering) return;

        player.Recover();
    }
}