using System.Linq;
using Domain.Common.Contracts.Creatures;
using Domain.Creatures.Conditions.Implementations;

namespace PoriginsServer.Server.Routines.Creatures;

public static class CreatureConditionRoutine
{
    public static void Execute(ICombatActor creature)
    {
        if (creature.IsDead) return;

        foreach (var (_, condition) in creature.Conditions.ToList())
        {
            if (condition.HasExpired)
            {
                condition.End();
                creature.RemoveCondition(condition);
            }

            if (condition is ConditionDamage damageCondition) damageCondition.Execute(creature);
        }
    }
}