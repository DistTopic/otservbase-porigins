namespace Domain.Pokemon;

/// <summary>
/// Pokemon move/attack damage categories
/// </summary>
public enum PokemonMoveCategory
{
    /// <summary>
    /// Weak single target attack (damage multiplier: 2.0)
    /// </summary>
    SingleTargetWeak,
    
    /// <summary>
    /// Normal single target attack (damage multiplier: 3.5)
    /// </summary>
    SingleTarget,
    
    /// <summary>
    /// Strong single target attack (damage multiplier: 4.0)
    /// </summary>
    SingleTargetStrong,
    
    /// <summary>
    /// Area target attack (damage multiplier: 3.0)
    /// </summary>
    AreaTarget,
    
    /// <summary>
    /// Front linear attack (damage multiplier: 5.0)
    /// </summary>
    FrontLinear,
    
    /// <summary>
    /// Front area attack (damage multiplier: 4.0)
    /// </summary>
    FrontArea,
    
    /// <summary>
    /// Area waves attack (damage multiplier: 2.75)
    /// </summary>
    AreaWaves,
    
    /// <summary>
    /// Passive ability (damage multiplier: 3.0)
    /// </summary>
    Passive,
    
    /// <summary>
    /// Ultimate attack (damage multiplier: 6.0)
    /// </summary>
    Ultimate
}

/// <summary>
/// Damage multiplier constants for Pokemon moves
/// </summary>
public static class PokemonMoveDamageMultipliers
{
    public static readonly Dictionary<PokemonMoveCategory, float> Multipliers = new()
    {
        { PokemonMoveCategory.SingleTargetWeak, 2.0f },
        { PokemonMoveCategory.SingleTarget, 3.5f },
        { PokemonMoveCategory.SingleTargetStrong, 4.0f },
        { PokemonMoveCategory.AreaTarget, 3.0f },
        { PokemonMoveCategory.FrontLinear, 5.0f },
        { PokemonMoveCategory.FrontArea, 4.0f },
        { PokemonMoveCategory.AreaWaves, 2.75f },
        { PokemonMoveCategory.Passive, 3.0f },
        { PokemonMoveCategory.Ultimate, 6.0f }
    };
}
