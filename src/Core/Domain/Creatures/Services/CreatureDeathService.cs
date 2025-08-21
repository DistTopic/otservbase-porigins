using Domain.Common.Combat;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Infrastructure;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Services;
using Domain.Common.Contracts.World;
using Domain.Common.Item;
using Domain.Creatures.Monster.Loot;

namespace Domain.Creatures.Services;

public class CreatureDeathService(
    IItemFactory itemFactory,
    IMap map,
    ILiquidPoolFactory liquidPoolFactory) : ICreatureDeathService
{
    public void Handle(ICombatActor deadCreature, IThing by, List<DamageRecord> damageRecords)
    {
        if (deadCreature is IMonster { IsSummon: true } summon)
        {
            // Fallback to direct map removal since we can't reference Server layer from Domain
            // The main GameCreatureManager fixes are already in place for the server layer
            map.RemoveCreature(summon);
            return;
        }

        ReplaceCreatureByCorpse(deadCreature, by);

        ProcessDamageRecords(deadCreature, by, damageRecords);
    }

    private static void ProcessDamageRecords(ICombatActor deadCreature, IThing by, List<DamageRecord> damageRecords)
    {
        foreach (var damageRecord in damageRecords)
        {
            if (damageRecord.Aggressor is not ICombatActor damageOwner) return;

            if (by is ICombatActor aggressor && damageOwner.CreatureId == aggressor.CreatureId)
            {
                aggressor.Kill(deadCreature, true);
                continue;
            }

            damageOwner.Kill(deadCreature);
        }
    }

    private void ReplaceCreatureByCorpse(ICreature creature, IThing killer)
    {
        creature.Corpse ??= itemFactory.CreateLootCorpse(creature.CorpseType, creature.Location, new Loot([]), killer);

        if (creature.Corpse is not IItem corpse) return;

        // If it's a monster with level data, save it to the corpse for Pokemon capture
        if (creature is IMonster monster && monster.Level > 1)
        {
            corpse.Attributes.SetCustomAttribute("OriginalLevel", monster.Level.ToString());
            corpse.Attributes.SetCustomAttribute("OriginalBoost", monster.Boost.ToString());
            
            // Set custom display name with level information using ItemAttribute.Name
            corpse.Attributes.SetAttribute(ItemAttribute.Name, $"fainted {monster.Name.ToLower()} [{monster.Level}]");
        }

        if (creature is IWalkableCreature walkable)
        {
            walkable.Tile.AddItem(corpse);
            
            // Fallback to direct map removal since we can't reference Server layer from Domain
            // The main GameCreatureManager fixes are already in place for the server layer
            map.RemoveCreature(creature);
        }

        corpse.Decay?.StartDecay();
    }

    private void CreateBlood(ICreature creature)
    {
        if (creature is not ICombatActor victim) return;
        var liquidColor = victim.BloodType switch
        {
            BloodType.Blood => LiquidColor.Red,
            BloodType.Slime => LiquidColor.Green,
            _ => LiquidColor.Red
        };

        var pool = liquidPoolFactory.Create(victim.Location, liquidColor);

        map.CreateBloodPool(pool, victim.Tile);
    }
}