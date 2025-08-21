using Domain.Common.Enums;

namespace Domain.Entities.Pokemon;

public class PokemonSpecies
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int PokedexNumber { get; set; }
    public PokemonType Type1 { get; set; }
    public PokemonType? Type2 { get; set; }

    // Base stats
    public int BaseHp { get; set; } = 50;
    public int BaseAttack { get; set; } = 50;
    public int BaseDefense { get; set; } = 50;
    public int BaseSpecialAttack { get; set; } = 50;
    public int BaseSpecialDefense { get; set; } = 50;
    public int BaseSpeed { get; set; } = 50;

    // Capture info
    public int CatchRate { get; set; } = 45;
    public int BaseExperience { get; set; } = 64;
    public PokemonGrowthRate GrowthRate { get; set; } = PokemonGrowthRate.MediumFast;

    // Gender ratio (percentage of males, -1 for genderless)
    public int GenderRatio { get; set; } = 50;
    
    // Shiny rate (1 in X chance, 0 = cannot be shiny)
    public int ShinyRate { get; set; } = 4096;

    // Appearance info (OTC specific)
    public int Looktype { get; set; } = 62;
    public int? AddonLooktype { get; set; }
    public ushort? DefaultAura { get; set; }

    // Other info
    public decimal Height { get; set; } = 1.0m;
    public decimal Weight { get; set; } = 10.0m;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public List<PokemonSpeciesAbility> Abilities { get; set; } = new();
    public List<PokemonVariant> Variants { get; set; } = new();

    // Methods
    public PokemonGender GenerateRandomGender(Random random)
    {
        if (GenderRatio == -1) return PokemonGender.Genderless;
        
        var roll = random.Next(1, 101);
        return roll <= GenderRatio ? PokemonGender.Male : PokemonGender.Female;
    }

    public PokemonAbility? SelectRandomAbility(Random random)
    {
        if (!Abilities.Any()) return null;

        var totalProbability = Abilities.Sum(a => a.ProbabilityPercentage);
        var roll = random.NextDouble() * (double)totalProbability;
        
        var cumulative = 0m;
        foreach (var ability in Abilities.OrderBy(a => a.SlotNumber))
        {
            cumulative += ability.ProbabilityPercentage;
            if (roll <= (double)cumulative)
            {
                return ability.Ability;
            }
        }

        return Abilities.First().Ability;
    }

    public PokemonVariant? RollForVariant(Random random)
    {
        foreach (var variant in Variants.OrderBy(v => v.SpawnRate))
        {
            var roll = random.Next(1, variant.SpawnRate + 1);
            if (roll == 1)
            {
                return variant;
            }
        }

        return null; // Base form
    }

    public bool CanBeShiny => ShinyRate > 0;
    
    public bool IsGenderless => GenderRatio == -1;
    
    public int GetBaseStat(StatType statType) => statType switch
    {
        StatType.HP => BaseHp,
        StatType.Attack => BaseAttack,
        StatType.Defense => BaseDefense,
        StatType.SpecialAttack => BaseSpecialAttack,
        StatType.SpecialDefense => BaseSpecialDefense,
        StatType.Speed => BaseSpeed,
        _ => 50
    };
}
