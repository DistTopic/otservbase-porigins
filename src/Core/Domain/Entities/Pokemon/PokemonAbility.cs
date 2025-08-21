namespace Domain.Entities.Pokemon;

public class PokemonAbility
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class PokemonSpeciesAbility
{
    public int Id { get; set; }
    public int PokemonSpeciesId { get; set; }
    public string AbilityId { get; set; } = string.Empty;
    public byte SlotNumber { get; set; } // 1 = Primary, 2 = Secondary, 3 = Hidden
    public decimal ProbabilityPercentage { get; set; } = 50.00m;

    // Navigation properties
    public PokemonSpecies? PokemonSpecies { get; set; }
    public PokemonAbility? Ability { get; set; }
}

public class PokemonVariant
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public int BasePokemonSpeciesId { get; set; }
    public string VariantName { get; set; } = string.Empty;
    public bool IsShiny { get; set; } = false;

    // Appearance overrides (OTC specific)
    public int? Looktype { get; set; }
    public int? AddonLooktype { get; set; }
    public ushort? Aura { get; set; }

    // Stat modifiers (multipliers, 1.0 = no change)
    public decimal HpModifier { get; set; } = 1.00m;
    public decimal AttackModifier { get; set; } = 1.00m;
    public decimal DefenseModifier { get; set; } = 1.00m;
    public decimal SpecialAttackModifier { get; set; } = 1.00m;
    public decimal SpecialDefenseModifier { get; set; } = 1.00m;
    public decimal SpeedModifier { get; set; } = 1.00m;

    // Type overrides (for regional forms)
    public string? Type1Override { get; set; }
    public string? Type2Override { get; set; }

    // Spawn rate (1 in X chance)
    public int SpawnRate { get; set; } = 1;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public PokemonSpecies? BasePokemonSpecies { get; set; }

    // Methods
    public int GetModifiedStat(StatType statType, int baseStat)
    {
        var modifier = GetStatModifier(statType);
        return (int)Math.Round(baseStat * (double)modifier);
    }

    private decimal GetStatModifier(StatType statType) => statType switch
    {
        StatType.HP => HpModifier,
        StatType.Attack => AttackModifier,
        StatType.Defense => DefenseModifier,
        StatType.SpecialAttack => SpecialAttackModifier,
        StatType.SpecialDefense => SpecialDefenseModifier,
        StatType.Speed => SpeedModifier,
        _ => 1.00m
    };
}
