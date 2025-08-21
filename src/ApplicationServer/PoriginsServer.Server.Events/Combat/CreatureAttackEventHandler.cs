using Domain.Common.Combat.Structs;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Services;

namespace PoriginsServer.Server.Events.Combat;

public class CreatureAttackEventHandler(IPlayerSkullService playerSkullService)
{
    public void Execute(ICreature creature, ICreature victim, CombatAttackResult[] attacks)
    {
        if (creature is IPlayer aggressor && victim is IPlayer victimPlayer)
            playerSkullService.UpdateSkullOnAttack(aggressor, victimPlayer);
    }
}