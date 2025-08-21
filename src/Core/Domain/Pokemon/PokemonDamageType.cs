namespace Domain.Pokemon;

/// <summary>
/// Pokemon-specific damage types that map to appropriate Tibia damage types
/// </summary>
public enum PokemonDamageType
{
    /// <summary>
    /// Normal/Fighting Pokemon moves - maps to Physical damage
    /// </summary>
    Normal,
    
    /// <summary>
    /// Fire Pokemon moves - maps to Fire damage
    /// </summary>
    Fire,
    
    /// <summary>
    /// Water/Ice Pokemon moves - maps to Ice damage
    /// </summary>
    Water,
    
    /// <summary>
    /// Electric Pokemon moves - maps to Energy damage
    /// </summary>
    Electric,
    
    /// <summary>
    /// Grass/Bug Pokemon moves - maps to Earth damage
    /// </summary>
    Grass,
    
    /// <summary>
    /// Poison/Dark Pokemon moves - maps to Death damage
    /// </summary>
    Poison,
    
    /// <summary>
    /// Psychic/Fairy Pokemon moves - maps to Holy damage
    /// </summary>
    Psychic,
    
    /// <summary>
    /// Rock/Ground Pokemon moves - maps to Physical damage
    /// </summary>
    Rock,
    
    /// <summary>
    /// Flying Pokemon moves - maps to Energy damage
    /// </summary>
    Flying,
    
    /// <summary>
    /// Ghost Pokemon moves - maps to Death damage
    /// </summary>
    Ghost,
    
    /// <summary>
    /// Steel Pokemon moves - maps to Physical damage
    /// </summary>
    Steel,
    
    /// <summary>
    /// Dragon Pokemon moves - maps to Elemental damage
    /// </summary>
    Dragon,
    
    /// <summary>
    /// Healing moves - maps to LifeDrain (negative = healing)
    /// </summary>
    Healing
}

/// <summary>
/// Utility class to map Pokemon damage types to Tibia damage types
/// </summary>
public static class PokemonDamageTypeMapper
{
    private static readonly Dictionary<PokemonDamageType, Domain.Common.Item.DamageType> _damageTypeMap = new()
    {
        { PokemonDamageType.Normal, Domain.Common.Item.DamageType.Physical },
        { PokemonDamageType.Fire, Domain.Common.Item.DamageType.Fire },
        { PokemonDamageType.Water, Domain.Common.Item.DamageType.Ice },
        { PokemonDamageType.Electric, Domain.Common.Item.DamageType.Energy },
        { PokemonDamageType.Grass, Domain.Common.Item.DamageType.Earth },
        { PokemonDamageType.Poison, Domain.Common.Item.DamageType.Death },
        { PokemonDamageType.Psychic, Domain.Common.Item.DamageType.Holy },
        { PokemonDamageType.Rock, Domain.Common.Item.DamageType.Physical },
        { PokemonDamageType.Flying, Domain.Common.Item.DamageType.Energy },
        { PokemonDamageType.Ghost, Domain.Common.Item.DamageType.Death },
        { PokemonDamageType.Steel, Domain.Common.Item.DamageType.Physical },
        { PokemonDamageType.Dragon, Domain.Common.Item.DamageType.Elemental },
        { PokemonDamageType.Healing, Domain.Common.Item.DamageType.LifeDrain }
    };
    
    /// <summary>
    /// Maps a Pokemon damage type to the appropriate Tibia damage type
    /// </summary>
    public static Domain.Common.Item.DamageType MapToTibiaDamageType(PokemonDamageType pokemonType)
    {
        return _damageTypeMap.TryGetValue(pokemonType, out var tibiaType) ? tibiaType : Domain.Common.Item.DamageType.Physical;
    }
    
    /// <summary>
    /// Gets the Pokemon damage type for a specific Pokemon move type
    /// </summary>
    public static PokemonDamageType GetPokemonDamageType(PokemonMoveType moveType)
    {
        return moveType switch
        {
            PokemonMoveType.Normal => PokemonDamageType.Normal,
            PokemonMoveType.Fire => PokemonDamageType.Fire,
            PokemonMoveType.Water => PokemonDamageType.Water,
            PokemonMoveType.Electric => PokemonDamageType.Electric,
            PokemonMoveType.Grass => PokemonDamageType.Grass,
            PokemonMoveType.Ice => PokemonDamageType.Water, // Ice uses Water damage type
            PokemonMoveType.Fighting => PokemonDamageType.Normal,
            PokemonMoveType.Poison => PokemonDamageType.Poison,
            PokemonMoveType.Ground => PokemonDamageType.Rock,
            PokemonMoveType.Flying => PokemonDamageType.Flying,
            PokemonMoveType.Psychic => PokemonDamageType.Psychic,
            PokemonMoveType.Bug => PokemonDamageType.Grass,
            PokemonMoveType.Rock => PokemonDamageType.Rock,
            PokemonMoveType.Ghost => PokemonDamageType.Ghost,
            PokemonMoveType.Dragon => PokemonDamageType.Dragon,
            PokemonMoveType.Dark => PokemonDamageType.Poison,
            PokemonMoveType.Steel => PokemonDamageType.Steel,
            PokemonMoveType.Fairy => PokemonDamageType.Psychic,
            _ => PokemonDamageType.Normal
        };
    }
}
