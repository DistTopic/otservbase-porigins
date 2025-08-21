using Domain.Common.Enums;

using Domain.Common.Item;

namespace Domain.Pokemon;

/// <summary>
/// Represents a Pokemon move/attack
/// </summary>
public class PokemonMove
{
    public string Name { get; set; } = string.Empty;
    public PokemonMoveType Type { get; set; }
    public PokemonMoveCategory Category { get; set; }
    public PokemonDamageType PokemonDamageType { get; set; }
    public ushort AreaEffect { get; set; }
    public bool BlockWalls { get; set; }
    public bool NeedDirection { get; set; }
    public int CooldownSeconds { get; set; }
    public float DamageMultiplier => 1.0f; // Simplified damage multiplier
    
    /// <summary>
    /// Gets the corresponding Tibia damage type for this Pokemon move
    /// </summary>
    public DamageType TibiaDamageType => PokemonDamageTypeMapper.MapToTibiaDamageType(PokemonDamageType);
    
    /// <summary>
    /// Calculates damage for this move based on attacker's stats
    /// </summary>
    public int CalculateDamage(int baseStat)
    {
        return (int)(baseStat * DamageMultiplier);
    }
}
