using Domain.Combat;
using Domain.Combat.Validation;
using Domain.Common.Contracts.World;
using Domain.Common.Location;
using Domain.Common.Helpers;
using Domain.Common.Contracts.Infrastructure;
using Domain.Common.Contracts.Creatures;

namespace Domain.Creatures.Monster.Combat;

internal static class TargetDetector
{
    /// <summary>
    ///     Updates monster target list
    /// </summary>
    public static void UpdateTargets(Monster monster, IMapTool mapTool)
    {
        if (monster.Targets.IsNull()) return;

        var nearest = ushort.MaxValue;
        var nearestSightClear = ushort.MaxValue;

        monster.Targets.NearestTarget = null;
        monster.Targets.NearestSightClearTarget = null;

        foreach (CombatTarget target in monster.Targets)
        {
            target.ResetFlags();

            // Remove dead creatures or creatures that no longer exist in the game/map
            if (target.Creature.IsDead || target.Creature.Tile == null)
            {
                monster.Targets.RemoveTarget(target.Creature);
                continue;
            }

            // Check if target is a dismissed summon (no master)
            if (target.Creature is ISummon summon && summon.Master == null)
            {
                monster.Targets.RemoveTarget(target.Creature);
                continue;
            }

            if (mapTool.SightClearChecker.Invoke(monster.Location, target.Creature.Location, true) &&
                target.IsInRange(monster))
            {
                target.SetAsHasSightClear();

                var offsetSightClear = monster.Location.GetSqmDistance(target.Creature.Location);

                if (offsetSightClear >= nearestSightClear) continue;
                nearestSightClear = offsetSightClear;
                monster.Targets.NearestSightClearTarget = target;
            }

            var targetIsUnreachable = IsTargetUnreachable(monster, target, mapTool);
            if (targetIsUnreachable.Unreachable) continue;

            target.SetAsReachable(targetIsUnreachable.Directions);

            var offset = monster.Location.GetSqmDistance(target.Creature.Location);

            if (offset >= nearest) continue;

            nearest = offset;
            monster.Targets.NearestTarget = target;
        }
    }

    private static (bool Unreachable, Direction[] Directions) IsTargetUnreachable(Monster monster, CombatTarget target,
        IMapTool mapTool)
    {
        var result = mapTool.PathFinder.Find(monster, target.Creature.Location, monster.PathSearchParams,
            monster.TileEnterRule);

        if (!result.Found) return (true, new Direction[0]);

        if (AttackValidation.CanAttack(monster, target.Creature).Failed) return (true, new Direction[0]);

        if (target.Creature.IsInvisible && !monster.CanSeeInvisible) return (true, new Direction[0]);

        return (false, result.Directions);
    }
}