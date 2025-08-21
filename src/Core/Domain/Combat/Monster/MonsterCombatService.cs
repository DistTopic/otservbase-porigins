using Domain.Combat.Attacks;
using Domain.Common.Combat.Structs;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Effects.Magical;
using Domain.Common.Helpers;
using Domain.Common.Location.Structs;
using Domain.Creatures.Monster;
using Domain.Spells;
using Serilog;

namespace Domain.Combat.Monster;

public class MonsterCombatService(IAttackService attackService, SpellService spellService, ILogger logger)
{
    public void Attack(IMonster monster, ICombatActor target)
    {
        // CRITICAL: Validate target still exists and is alive before any attack
        if (target == null || target.IsDead || target.Tile == null)
        {
            monster.StopAttack();
            return;
        }
        
        // ADDITIONAL CHECK: Validate target is not a "ghost" - check if it's really in the map
        if (target.Location == null || target.Location == Location.Zero)
        {
            monster.StopAttack();
            return;
        }

        // Check if monster is a summon (Pokemon) - summons can attack even if not hostile
        bool isSummon = monster is ISummon;
        
        // Check if monster can attack:
        // 1. It's a summon (Pokemon)
        // 2. It's hostile by nature
        // 3. It has a current target (actively in combat)
        bool canAttack = isSummon || monster.IsHostile || monster.CurrentTarget != null;
        
        if (!canAttack) return;
        
        if (monster.Metadata.Attacks.Length == 0) return;

        var maxNumberOfAttacks = (int)Math.Min(2, Math.Ceiling(monster.Metadata.Attacks.Length / 1.5));
        const int comboChance = 50;

        var numberOfAttacks = 0;
        foreach (var attack in monster.Metadata.Attacks)
        {
            if (numberOfAttacks > maxNumberOfAttacks) break;

            if (attack.AttackChance < GameRandom.Random.Next(0, maxValue: 100))
                continue;

            if (attack.CombatParameter is null)
            {
                logger.Warning("Combat attack not found for monster: {MonsterName}", monster.Name);
                continue;
            }

            if (!PerformAttack(monster, target, attack)) continue;

            monster.PostAttack(attack);

            numberOfAttacks++;

            if (GameRandom.Random.Next(0, maxValue: 100) > comboChance) break;
        }
    }

    private bool PerformAttack(IMonster monster, ICombatActor target, MonsterCombatType type)
    {
        if (type.Spell is not null)
            return spellService.Cast(monster, type.NeedTarget ? target : null, type.Spell, false);

        var combatParameter = type.CombatParameter;

        combatParameter.CoordinateArea = CreateArea(type, monster, target);

        return attackService.Execute(new AttackInput(monster, type.NeedTarget ? target : null, combatParameter))
            .Result.Succeeded;
    }

    private static Coordinate[] CreateArea(MonsterCombatType type, IMonster monster, ICombatActor target)
    {
        if (type.CombatParameter.Radius == 0 && type.CombatParameter.Length == 0 &&
            type.CombatParameter.Spread == 0)
            return null;

        var range = type.CombatParameter.Range;

        var origin = type.NeedTarget ? target.Location : monster.Location;

        if (range > 0 && !type.NeedTarget && target is null)
        {
            var x = (ushort)GameRandom.Random.Next(-range.Value, maxValue: range.Value);
            var y = (ushort)GameRandom.Random.Next(-range.Value, maxValue: range.Value);

            origin = new Location((ushort)(origin.X + x), (ushort)(origin.Y + y), origin.Z);
        }

        if (type.CombatParameter.Radius > 0)
            return type.CombatParameter.CoordinateArea =
                ExplosionEffect.Create(origin, type.CombatParameter.Radius).ToArray();

        return type.CombatParameter.CoordinateArea = SpreadEffect.Create(origin, monster.Direction,
            type.CombatParameter.Length, type.CombatParameter.Spread);
    }
}