using Domain.Common.Contracts.Creatures;

namespace PoriginsServer.Server.Routines.Creatures.Monster;

public static class MonsterYellRoutine
{
    public static void Execute(IMonster monster)
    {
        if (monster.IsDead) return;

        monster.Yell();
    }
}