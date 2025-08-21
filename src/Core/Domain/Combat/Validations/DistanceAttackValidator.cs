using Domain.Common.Combat.Structs;
using Domain.Common.Contracts.Creatures;

namespace Domain.Combat.Validations;

public static class DistanceAttackValidator
{
    public static bool IsValid(AttackInput attackInput)
    {
        if (!attackInput.HasTarget) return true;

        var aggressor = attackInput.Aggressor;
        var target = attackInput.Target;

        if (aggressor is ICreature creature && !creature.CanSee(target.Location)) return false;

        var sqmDistance = target.Location.GetMaxSqmDistance(aggressor.Location);

        var maxRange = Math.Max(attackInput.Parameters.Range ?? 1, (byte)1);

        return maxRange >= sqmDistance;
    }
}