using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Helpers;
using Domain.Common.Results;

namespace Domain.Combat.Validation;

public static class AttackValidation
{
    public static Result CanAttack(ICombatActor aggressor, ICombatActor victim)
    {
        if (Guard.AnyNull(aggressor, victim) || aggressor.Equals(victim)) return Result.NotPossible;

        if (victim.IsDead || aggressor.IsDead) return Result.Fail(InvalidOperation.CreatureIsDead);

        // Check if victim is a dismissed summon (no master)
        if (victim is ISummon summon && summon.Master == null)
        {
            return Result.Fail(InvalidOperation.CreatureIsDead);
        }

        if (!aggressor.CanSee(victim.Location)) return Result.Fail(InvalidOperation.CreatureIsNotReachable);

        if (!aggressor.Location.SameFloorAs(victim.Location))
            return Result.Fail(InvalidOperation.CreatureIsNotReachable);

        if (aggressor.Tile?.ProtectionZone ?? false)
            return Result.Fail(InvalidOperation.CannotAttackWhileInProtectionZone);

        if (victim.Tile?.ProtectionZone ?? false)
            return Result.Fail(InvalidOperation.CannotAttackPersonInProtectionZone);

        // Pokemon battle system: All players can attack - like pokedashpota
        // Players with Pokemon deal minimal damage, Pokemon do the real fighting
        // Players without Pokemon deal normal damage
        return Result.Success;
    }
}