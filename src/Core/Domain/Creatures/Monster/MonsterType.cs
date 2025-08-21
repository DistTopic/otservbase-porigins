using System.Collections.Immutable;
using Domain.Common.Contracts.Combat;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Creatures.Monsters;
using Domain.Common.Creatures;
using Domain.Common.Enums;
using Domain.Common.Item;
using Domain.Creatures.Monster.Combat;

namespace Domain.Creatures.Monster;

public sealed class MonsterType : IMonsterType
{
    public CombatStrategy CombatStrategy { get; set; }
    public ushort ManaCost { get; set; }
    public float? CatchChance { get; set; }
    public string Description { get; set; }
    public string Name { get; set; }
    public string NameDescription { get; set; }
    public Race Race { get; set; }
    public uint Experience { get; set; }
    public ushort Speed { get; set; }
    public uint Health { get; set; }
    public uint MaxHealth { get; set; }
    public IDictionary<LookType, ushort> Look { get; set; }
    public IIntervalChance TargetChance { get; set; }

    public IDictionary<CreatureFlagAttribute, ushort> Flags { get; set; } =
        new Dictionary<CreatureFlagAttribute, ushort>();

    public bool HasFlag(CreatureFlagAttribute flag)
    {
        return Flags.TryGetValue(flag, out var value) && value > 0;
    }

    public MonsterCombatType[] Attacks { get; set; }
    public Dictionary<string, MonsterCombatType> Spells { get; set; }
    public ushort Armor { get; set; }
    public ushort Defense { get; set; }
    public ICombatDefense[] Defenses { get; set; }
    public IIntervalChance VoiceConfig { get; set; }
    public Voice[] Voices { get; set; }
    public ImmutableDictionary<DamageType, sbyte> ElementResistance { get; set; }
    public ushort Immunities { get; set; }
    public Loot.Loot Loot { get; set; }
    public byte MaxSummons { get; set; }
    public IMonsterSummon[] Summons { get; set; }
    public bool HasDistanceAttack { get; set; }
    public byte MaxRangeDistanceAttack { get; set; }

    // Pokemon-specific properties based on PokeDashPota system
    public CreatureRace Race2 { get; set; } = CreatureRace.None;
    public PokemonType? PrimaryType { get; set; }
    public PokemonType? SecondaryType { get; set; }
    public ushort MinLevel { get; set; } = 1;
    public ushort MaxLevel { get; set; } = 1;
    public ushort LookType { get; set; }
    public ushort CorpseId { get; set; }
    public Dictionary<string, object> XmlFlags { get; set; } = new();
    public List<MonsterAttack> XmlAttacks { get; set; } = new();
    public List<MonsterDefense> XmlDefenses { get; set; } = new();
    public Dictionary<string, int> Resistances { get; set; } = new();
    public Dictionary<DamageType, int> ElementEffectiveness { get; set; } = new();
    public Dictionary<string, bool> XmlImmunities { get; set; } = new();
    public List<string> XmlVoices { get; set; } = new();
    public List<MonsterLoot> XmlLoot { get; set; } = new();
    public List<PokemonMove> Moves { get; set; } = new();
    public List<PokemonEvolution> Evolutions { get; set; } = new();

    /// <summary>
    /// Checks if this Pokemon has dual typing like in PokeDashPota
    /// </summary>
    public bool HasDualType => SecondaryType.HasValue && SecondaryType != PrimaryType;

    /// <summary>
    /// Gets all types for this Pokemon (primary and secondary if exists)
    /// </summary>
    public IEnumerable<PokemonType> GetTypes()
    {
        if (PrimaryType.HasValue)
            yield return PrimaryType.Value;
        
        if (HasDualType)
            yield return SecondaryType!.Value;
    }

    /// <summary>
    /// Converts PokemonType to CreatureRace for backward compatibility
    /// </summary>
    public CreatureRace ConvertPokemonTypeToRace(PokemonType pokemonType)
    {
        return pokemonType switch
        {
            PokemonType.Normal => CreatureRace.Normal,
            PokemonType.Fire => CreatureRace.Fire,
            PokemonType.Water => CreatureRace.Water,
            PokemonType.Electric => CreatureRace.Electric,
            PokemonType.Grass => CreatureRace.Grass,
            PokemonType.Ice => CreatureRace.Ice,
            PokemonType.Fighting => CreatureRace.Fighting,
            PokemonType.Poison => CreatureRace.Poison,
            PokemonType.Ground => CreatureRace.Ground,
            PokemonType.Flying => CreatureRace.Flying,
            PokemonType.Psychic => CreatureRace.Psychic,
            PokemonType.Bug => CreatureRace.Bug,
            PokemonType.Rock => CreatureRace.Rock,
            PokemonType.Ghost => CreatureRace.Ghost,
            PokemonType.Dragon => CreatureRace.Dragon,
            PokemonType.Dark => CreatureRace.Dark,
            PokemonType.Steel => CreatureRace.Steel,
            PokemonType.Fairy => CreatureRace.Fairy,
            _ => CreatureRace.None
        };
    }
}