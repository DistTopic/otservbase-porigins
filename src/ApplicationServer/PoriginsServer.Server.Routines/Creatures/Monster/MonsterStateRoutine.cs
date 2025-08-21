using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Services;
using Domain.Creatures.Monster.Services;

namespace PoriginsServer.Server.Routines.Creatures.Monster;

public static class MonsterStateRoutine
{
    public static void Execute(IMonster monster, ISummonService summonService)
    {
        MonsterStateService.Run(monster, summonService);
    }
}