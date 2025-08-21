using Domain.Common.Enums;

namespace Domain.Entities.Pokemon;

/// <summary>
/// Represents a Pokemon captured by a player with complete level and stats system
/// </summary>
public class CapturedPokemon
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public int PlayerId { get; set; }
    public string PokemonName { get; set; } = string.Empty;
    public string? Nickname { get; set; }
    public int Level { get; set; } = 1;
    public long Experience { get; set; } = 0;
    public int CurrentHealth { get; set; }
    public int MaxHealth { get; set; }

    // Base Stats (from species)
    public int BaseAttack { get; set; } = 10;
    public int BaseDefense { get; set; } = 10;
    public int BaseSpecialAttack { get; set; } = 10;
    public int BaseSpecialDefense { get; set; } = 10;
    public int BaseSpeed { get; set; } = 10;
    public int BaseHp { get; set; } = 10;

    // Calculated Stats (updated on level up)
    public int Attack { get; set; } = 10;
    public int Defense { get; set; } = 10;
    public int SpecialAttack { get; set; } = 10;
    public int SpecialDefense { get; set; } = 10;
    public int Speed { get; set; } = 10;
    public int HpStat { get; set; } = 10;

    // IVs (Individual Values) - 0-31 for each stat
    public byte IVAttack { get; set; } = 0;
    public byte IVDefense { get; set; } = 0;
    public byte IVSpecialAttack { get; set; } = 0;
    public byte IVSpecialDefense { get; set; } = 0;
    public byte IVSpeed { get; set; } = 0;
    public byte IVHp { get; set; } = 0;

    // EVs (Effort Values) - 0-255 for each stat, max 510 total
    public byte EVAttack { get; set; } = 0;
    public byte EVDefense { get; set; } = 0;
    public byte EVSpecialAttack { get; set; } = 0;
    public byte EVSpecialDefense { get; set; } = 0;
    public byte EVSpeed { get; set; } = 0;
    public byte EVHp { get; set; } = 0;

    // Available EV points to distribute (5 per level)
    public int AvailableEVPoints { get; set; } = 5;

    public PokemonNature Nature { get; set; } = PokemonNature.Hardy;
    public string? Ability { get; set; }
    public PokemonGender Gender { get; set; } = PokemonGender.Genderless;
    public bool IsShiny { get; set; } = false;
    public byte Happiness { get; set; } = 70;

    // Equipment slots (max 2 items)
    public string? HeldItem1 { get; set; }
    public string? HeldItem2 { get; set; }

    // TMs/Moves learned (max 2)
    public string? TmMove1 { get; set; }
    public string? TmMove2 { get; set; }

    public string PokeballType { get; set; } = "pokeball";
    public bool IsActive { get; set; } = false;
    public DateTime? ExpiresAt { get; set; }

    // Appearance customization (OTC specific)
    public ushort? Looktype { get; set; }
    public ushort? Aura { get; set; }
    public ushort? Addon { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime CapturedAt { get; set; } = DateTime.UtcNow;

    // Calculated properties
    public string DisplayName => string.IsNullOrEmpty(Nickname) 
        ? $"{PokemonName} [{Level}]" 
        : $"{Nickname} [{Level}]";
        
    public int TotalEVs => EVAttack + EVDefense + EVSpecialAttack + EVSpecialDefense + EVSpeed + EVHp;
    
    /// <summary>
    /// Gets the experience required for the next level
    /// </summary>
    public long ExperienceToNextLevel => GetExperienceForLevel(Level + 1) - Experience;

    /// <summary>
    /// Calculates experience required for a specific level using medium-slow growth rate
    /// </summary>
    public static long GetExperienceForLevel(int level)
    {
        if (level <= 1) return 0;
        
        // Using medium-slow growth rate formula: (6/5) * level^3 - 15 * level^2 + 100 * level - 140
        return (long)(1.2 * Math.Pow(level, 3) - 15 * Math.Pow(level, 2) + 100 * level - 140);
    }

    /// <summary>
    /// Adds experience and handles level ups
    /// </summary>
    public bool AddExperience(long experienceGained)
    {
        if (Level >= 100) return false; // Max level reached
        
        Experience += experienceGained;
        bool leveledUp = false;
        
        // Check for level ups
        while (Level < 100 && Experience >= GetExperienceForLevel(Level + 1))
        {
            Level++;
            AvailableEVPoints += 5; // 5 EV points per level
            leveledUp = true;
            
            // Recalculate stats after level up
            RecalculateStats();
        }
        
        return leveledUp;
    }

    /// <summary>
    /// Recalculates all stats based on level, IVs, EVs and nature
    /// </summary>
    public void RecalculateStats()
    {
        HpStat = CalculateStat(StatType.HP, BaseHp);
        Attack = CalculateStat(StatType.Attack, BaseAttack);
        Defense = CalculateStat(StatType.Defense, BaseDefense);
        SpecialAttack = CalculateStat(StatType.SpecialAttack, BaseSpecialAttack);
        SpecialDefense = CalculateStat(StatType.SpecialDefense, BaseSpecialDefense);
        Speed = CalculateStat(StatType.Speed, BaseSpeed);
        
        // Update max health
        MaxHealth = HpStat;
        if (CurrentHealth <= 0) CurrentHealth = MaxHealth;
    }

    /// <summary>
    /// Calculates a specific stat value based on Pokemon formula
    /// </summary>
    public int CalculateStat(StatType statType, int baseStat)
    {
        var iv = GetIV(statType);
        var ev = GetEV(statType);
        var natureModifier = GetNatureModifier(statType);

        if (statType == StatType.HP)
        {
            return (int)Math.Floor(((2 * baseStat + iv + Math.Floor(ev / 4.0)) * Level / 100.0) + Level + 10);
        }

        var basCalc = Math.Floor(((2 * baseStat + iv + Math.Floor(ev / 4.0)) * Level / 100.0) + 5);
        return (int)Math.Floor(basCalc * natureModifier);
    }

    /// <summary>
    /// Generates random IVs with higher values being progressively rarer
    /// </summary>
    public void GenerateRandomIVs()
    {
        var random = new Random();
        
        IVHp = GenerateRandomIV(random);
        IVAttack = GenerateRandomIV(random);
        IVDefense = GenerateRandomIV(random);
        IVSpecialAttack = GenerateRandomIV(random);
        IVSpecialDefense = GenerateRandomIV(random);
        IVSpeed = GenerateRandomIV(random);
    }

    /// <summary>
    /// Generates a single random IV with weighted distribution (higher values are rarer)
    /// </summary>
    private static byte GenerateRandomIV(Random random)
    {
        // Weighted distribution: 0-15 (common), 16-25 (uncommon), 26-31 (rare)
        double roll = random.NextDouble();
        
        if (roll < 0.60) // 60% chance for 0-15 (common)
        {
            return (byte)random.Next(0, 16);
        }
        else if (roll < 0.90) // 30% chance for 16-25 (uncommon)
        {
            return (byte)random.Next(16, 26);
        }
        else // 10% chance for 26-31 (rare/perfect)
        {
            return (byte)random.Next(26, 32);
        }
    }

    public long GetExperienceForNextLevel()
    {
        return GetExperienceForLevel(Level + 1);
    }

    public bool CanLevelUp()
    {
        return Experience >= GetExperienceForNextLevel() && Level < 100;
    }

    private byte GetIV(StatType statType) => statType switch
    {
        StatType.HP => IVHp,
        StatType.Attack => IVAttack,
        StatType.Defense => IVDefense,
        StatType.SpecialAttack => IVSpecialAttack,
        StatType.SpecialDefense => IVSpecialDefense,
        StatType.Speed => IVSpeed,
        _ => 0
    };

    private byte GetEV(StatType statType) => statType switch
    {
        StatType.HP => EVHp,
        StatType.Attack => EVAttack,
        StatType.Defense => EVDefense,
        StatType.SpecialAttack => EVSpecialAttack,
        StatType.SpecialDefense => EVSpecialDefense,
        StatType.Speed => EVSpeed,
        _ => 0
    };

    private double GetNatureModifier(StatType statType)
    {
        return Nature switch
        {
            PokemonNature.Lonely when statType == StatType.Attack => 1.1,
            PokemonNature.Lonely when statType == StatType.Defense => 0.9,
            PokemonNature.Brave when statType == StatType.Attack => 1.1,
            PokemonNature.Brave when statType == StatType.Speed => 0.9,
            PokemonNature.Adamant when statType == StatType.Attack => 1.1,
            PokemonNature.Adamant when statType == StatType.SpecialAttack => 0.9,
            PokemonNature.Naughty when statType == StatType.Attack => 1.1,
            PokemonNature.Naughty when statType == StatType.SpecialDefense => 0.9,
            // Add more nature modifiers as needed
            _ => 1.0
        };
    }
}

public enum StatType
{
    HP,
    Attack,
    Defense,
    SpecialAttack,
    SpecialDefense,
    Speed
}
