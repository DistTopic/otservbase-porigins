using Domain.Common.Enums;
using Domain.Common.Item;
using System.Collections.Immutable;

namespace Domain.Pokemon;

/// <summary>
/// Pokemon type effectiveness system based on PokeDashPota's element map system
/// Handles type advantages, weaknesses, and immunities like official Pokemon games
/// </summary>
public static class PokemonTypeEffectiveness
{
    // Type effectiveness multipliers (as percentages like PokeDashPota)
    private const int SUPER_EFFECTIVE = 200; // 2x damage
    private const int NORMAL_DAMAGE = 100;   // 1x damage
    private const int NOT_VERY_EFFECTIVE = 50; // 0.5x damage
    private const int NO_EFFECT = 0;         // 0x damage (immune)

    /// <summary>
    /// Type effectiveness chart mapping attacker type to defender types and effectiveness
    /// Based on official Pokemon type chart and PokeDashPota's element system
    /// </summary>
    private static readonly ImmutableDictionary<PokemonType, ImmutableDictionary<PokemonType, int>> TypeChart =
        new Dictionary<PokemonType, ImmutableDictionary<PokemonType, int>>
        {
            [PokemonType.Normal] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Rock] = NOT_VERY_EFFECTIVE,
                [PokemonType.Ghost] = NO_EFFECT,
                [PokemonType.Steel] = NOT_VERY_EFFECTIVE
            }.ToImmutableDictionary(),

            [PokemonType.Fire] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Grass] = SUPER_EFFECTIVE,
                [PokemonType.Ice] = SUPER_EFFECTIVE,
                [PokemonType.Bug] = SUPER_EFFECTIVE,
                [PokemonType.Steel] = SUPER_EFFECTIVE,
                [PokemonType.Fire] = NOT_VERY_EFFECTIVE,
                [PokemonType.Water] = NOT_VERY_EFFECTIVE,
                [PokemonType.Rock] = NOT_VERY_EFFECTIVE,
                [PokemonType.Dragon] = NOT_VERY_EFFECTIVE
            }.ToImmutableDictionary(),

            [PokemonType.Water] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Fire] = SUPER_EFFECTIVE,
                [PokemonType.Ground] = SUPER_EFFECTIVE,
                [PokemonType.Rock] = SUPER_EFFECTIVE,
                [PokemonType.Water] = NOT_VERY_EFFECTIVE,
                [PokemonType.Grass] = NOT_VERY_EFFECTIVE,
                [PokemonType.Dragon] = NOT_VERY_EFFECTIVE
            }.ToImmutableDictionary(),

            [PokemonType.Electric] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Water] = SUPER_EFFECTIVE,
                [PokemonType.Flying] = SUPER_EFFECTIVE,
                [PokemonType.Electric] = NOT_VERY_EFFECTIVE,
                [PokemonType.Grass] = NOT_VERY_EFFECTIVE,
                [PokemonType.Dragon] = NOT_VERY_EFFECTIVE,
                [PokemonType.Ground] = NO_EFFECT
            }.ToImmutableDictionary(),

            [PokemonType.Grass] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Water] = SUPER_EFFECTIVE,
                [PokemonType.Ground] = SUPER_EFFECTIVE,
                [PokemonType.Rock] = SUPER_EFFECTIVE,
                [PokemonType.Fire] = NOT_VERY_EFFECTIVE,
                [PokemonType.Grass] = NOT_VERY_EFFECTIVE,
                [PokemonType.Poison] = NOT_VERY_EFFECTIVE,
                [PokemonType.Flying] = NOT_VERY_EFFECTIVE,
                [PokemonType.Bug] = NOT_VERY_EFFECTIVE,
                [PokemonType.Dragon] = NOT_VERY_EFFECTIVE,
                [PokemonType.Steel] = NOT_VERY_EFFECTIVE
            }.ToImmutableDictionary(),

            [PokemonType.Ice] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Grass] = SUPER_EFFECTIVE,
                [PokemonType.Ground] = SUPER_EFFECTIVE,
                [PokemonType.Flying] = SUPER_EFFECTIVE,
                [PokemonType.Dragon] = SUPER_EFFECTIVE,
                [PokemonType.Fire] = NOT_VERY_EFFECTIVE,
                [PokemonType.Water] = NOT_VERY_EFFECTIVE,
                [PokemonType.Ice] = NOT_VERY_EFFECTIVE,
                [PokemonType.Steel] = NOT_VERY_EFFECTIVE
            }.ToImmutableDictionary(),

            [PokemonType.Fighting] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Normal] = SUPER_EFFECTIVE,
                [PokemonType.Ice] = SUPER_EFFECTIVE,
                [PokemonType.Rock] = SUPER_EFFECTIVE,
                [PokemonType.Dark] = SUPER_EFFECTIVE,
                [PokemonType.Steel] = SUPER_EFFECTIVE,
                [PokemonType.Poison] = NOT_VERY_EFFECTIVE,
                [PokemonType.Flying] = NOT_VERY_EFFECTIVE,
                [PokemonType.Psychic] = NOT_VERY_EFFECTIVE,
                [PokemonType.Bug] = NOT_VERY_EFFECTIVE,
                [PokemonType.Fairy] = NOT_VERY_EFFECTIVE,
                [PokemonType.Ghost] = NO_EFFECT
            }.ToImmutableDictionary(),

            [PokemonType.Poison] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Grass] = SUPER_EFFECTIVE,
                [PokemonType.Fairy] = SUPER_EFFECTIVE,
                [PokemonType.Poison] = NOT_VERY_EFFECTIVE,
                [PokemonType.Ground] = NOT_VERY_EFFECTIVE,
                [PokemonType.Rock] = NOT_VERY_EFFECTIVE,
                [PokemonType.Ghost] = NOT_VERY_EFFECTIVE,
                [PokemonType.Steel] = NO_EFFECT
            }.ToImmutableDictionary(),

            [PokemonType.Ground] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Fire] = SUPER_EFFECTIVE,
                [PokemonType.Electric] = SUPER_EFFECTIVE,
                [PokemonType.Poison] = SUPER_EFFECTIVE,
                [PokemonType.Rock] = SUPER_EFFECTIVE,
                [PokemonType.Steel] = SUPER_EFFECTIVE,
                [PokemonType.Grass] = NOT_VERY_EFFECTIVE,
                [PokemonType.Bug] = NOT_VERY_EFFECTIVE,
                [PokemonType.Flying] = NO_EFFECT
            }.ToImmutableDictionary(),

            [PokemonType.Flying] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Electric] = NOT_VERY_EFFECTIVE,
                [PokemonType.Grass] = SUPER_EFFECTIVE,
                [PokemonType.Fighting] = SUPER_EFFECTIVE,
                [PokemonType.Bug] = SUPER_EFFECTIVE,
                [PokemonType.Rock] = NOT_VERY_EFFECTIVE,
                [PokemonType.Steel] = NOT_VERY_EFFECTIVE
            }.ToImmutableDictionary(),

            [PokemonType.Psychic] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Fighting] = SUPER_EFFECTIVE,
                [PokemonType.Poison] = SUPER_EFFECTIVE,
                [PokemonType.Psychic] = NOT_VERY_EFFECTIVE,
                [PokemonType.Steel] = NOT_VERY_EFFECTIVE,
                [PokemonType.Dark] = NO_EFFECT
            }.ToImmutableDictionary(),

            [PokemonType.Bug] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Grass] = SUPER_EFFECTIVE,
                [PokemonType.Psychic] = SUPER_EFFECTIVE,
                [PokemonType.Dark] = SUPER_EFFECTIVE,
                [PokemonType.Fire] = NOT_VERY_EFFECTIVE,
                [PokemonType.Fighting] = NOT_VERY_EFFECTIVE,
                [PokemonType.Poison] = NOT_VERY_EFFECTIVE,
                [PokemonType.Flying] = NOT_VERY_EFFECTIVE,
                [PokemonType.Ghost] = NOT_VERY_EFFECTIVE,
                [PokemonType.Steel] = NOT_VERY_EFFECTIVE,
                [PokemonType.Fairy] = NOT_VERY_EFFECTIVE
            }.ToImmutableDictionary(),

            [PokemonType.Rock] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Fire] = SUPER_EFFECTIVE,
                [PokemonType.Ice] = SUPER_EFFECTIVE,
                [PokemonType.Flying] = SUPER_EFFECTIVE,
                [PokemonType.Bug] = SUPER_EFFECTIVE,
                [PokemonType.Fighting] = NOT_VERY_EFFECTIVE,
                [PokemonType.Ground] = NOT_VERY_EFFECTIVE,
                [PokemonType.Steel] = NOT_VERY_EFFECTIVE
            }.ToImmutableDictionary(),

            [PokemonType.Ghost] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Psychic] = SUPER_EFFECTIVE,
                [PokemonType.Ghost] = SUPER_EFFECTIVE,
                [PokemonType.Dark] = NOT_VERY_EFFECTIVE,
                [PokemonType.Normal] = NO_EFFECT
            }.ToImmutableDictionary(),

            [PokemonType.Dragon] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Dragon] = SUPER_EFFECTIVE,
                [PokemonType.Steel] = NOT_VERY_EFFECTIVE,
                [PokemonType.Fairy] = NO_EFFECT
            }.ToImmutableDictionary(),

            [PokemonType.Dark] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Psychic] = SUPER_EFFECTIVE,
                [PokemonType.Ghost] = SUPER_EFFECTIVE,
                [PokemonType.Fighting] = NOT_VERY_EFFECTIVE,
                [PokemonType.Dark] = NOT_VERY_EFFECTIVE,
                [PokemonType.Fairy] = NOT_VERY_EFFECTIVE
            }.ToImmutableDictionary(),

            [PokemonType.Steel] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Ice] = SUPER_EFFECTIVE,
                [PokemonType.Rock] = SUPER_EFFECTIVE,
                [PokemonType.Fairy] = SUPER_EFFECTIVE,
                [PokemonType.Fire] = NOT_VERY_EFFECTIVE,
                [PokemonType.Water] = NOT_VERY_EFFECTIVE,
                [PokemonType.Electric] = NOT_VERY_EFFECTIVE,
                [PokemonType.Steel] = NOT_VERY_EFFECTIVE
            }.ToImmutableDictionary(),

            [PokemonType.Fairy] = new Dictionary<PokemonType, int>
            {
                [PokemonType.Fighting] = SUPER_EFFECTIVE,
                [PokemonType.Dragon] = SUPER_EFFECTIVE,
                [PokemonType.Dark] = SUPER_EFFECTIVE,
                [PokemonType.Fire] = NOT_VERY_EFFECTIVE,
                [PokemonType.Poison] = NOT_VERY_EFFECTIVE,
                [PokemonType.Steel] = NOT_VERY_EFFECTIVE
            }.ToImmutableDictionary()
        }.ToImmutableDictionary();

    /// <summary>
    /// Calculates type effectiveness when attacking a Pokemon with one or two types
    /// Returns damage multiplier as percentage (100 = normal damage, 200 = super effective, etc.)
    /// </summary>
    /// <param name="attackingType">The type of the attack</param>
    /// <param name="defendingTypes">The types of the defending Pokemon</param>
    /// <returns>Damage multiplier as percentage</returns>
    public static int GetEffectiveness(PokemonType attackingType, params PokemonType[] defendingTypes)
    {
        if (defendingTypes.Length == 0)
            return NORMAL_DAMAGE;

        // Start with normal effectiveness
        var totalEffectiveness = NORMAL_DAMAGE;

        // Calculate effectiveness against each defending type
        foreach (var defendingType in defendingTypes)
        {
            var singleEffectiveness = GetSingleTypeEffectiveness(attackingType, defendingType);
            
            // Multiply effectiveness (convert from percentage for calculation)
            totalEffectiveness = (totalEffectiveness * singleEffectiveness) / 100;
        }

        return totalEffectiveness;
    }

    /// <summary>
    /// Gets effectiveness against a single type
    /// </summary>
    private static int GetSingleTypeEffectiveness(PokemonType attackingType, PokemonType defendingType)
    {
        if (!TypeChart.TryGetValue(attackingType, out var attackerChart))
            return NORMAL_DAMAGE;

        return attackerChart.TryGetValue(defendingType, out var effectiveness) 
            ? effectiveness 
            : NORMAL_DAMAGE;
    }

    /// <summary>
    /// Converts Pokemon type effectiveness to DamageType resistance map like PokeDashPota
    /// </summary>
    /// <param name="pokemonTypes">Pokemon types to convert</param>
    /// <returns>Resistance map for DamageType system</returns>
    public static Dictionary<DamageType, int> ConvertToElementMap(params PokemonType[] pokemonTypes)
    {
        var elementMap = new Dictionary<DamageType, int>();

        // Map Pokemon types to DamageTypes
        var damageTypeMapping = new Dictionary<PokemonType, DamageType>
        {
            [PokemonType.Normal] = DamageType.Physical,
            [PokemonType.Fire] = DamageType.Fire,
            [PokemonType.Water] = DamageType.Physical, // Using physical as base
            [PokemonType.Electric] = DamageType.Energy,
            [PokemonType.Grass] = DamageType.Earth,
            [PokemonType.Ice] = DamageType.Ice,
            [PokemonType.Fighting] = DamageType.Physical,
            [PokemonType.Poison] = DamageType.Earth,
            [PokemonType.Ground] = DamageType.Earth,
            [PokemonType.Flying] = DamageType.Energy,
            [PokemonType.Psychic] = DamageType.Energy,
            [PokemonType.Bug] = DamageType.Physical,
            [PokemonType.Rock] = DamageType.Earth,
            [PokemonType.Ghost] = DamageType.Death,
            [PokemonType.Dragon] = DamageType.Fire,
            [PokemonType.Dark] = DamageType.Death,
            [PokemonType.Steel] = DamageType.Physical,
            [PokemonType.Fairy] = DamageType.Holy
        };

        // Calculate resistance against each damage type
        foreach (var damageType in Enum.GetValues<DamageType>())
        {
            // Find corresponding Pokemon type for this damage type
            var correspondingPokemonType = damageTypeMapping.FirstOrDefault(kvp => kvp.Value == damageType).Key;
            
            if (correspondingPokemonType != default)
            {
                // Calculate effectiveness of this damage type against our Pokemon types
                var effectiveness = GetEffectiveness(correspondingPokemonType, pokemonTypes);
                
                // Convert effectiveness to resistance percentage (inverted)
                // If attack is super effective (200%), we take more damage, so resistance is low
                // If attack is not very effective (50%), we take less damage, so resistance is high
                var resistance = effectiveness switch
                {
                    >= 200 => -50, // Take 50% more damage (weak to this type)
                    > 100 => -(effectiveness - 100), // Proportional weakness
                    100 => 0, // Normal damage
                    > 0 => 100 - effectiveness, // Resistance
                    0 => 100, // Complete immunity
                    _ => 0
                };

                elementMap[damageType] = resistance;
            }
        }

        return elementMap;
    }

    /// <summary>
    /// Gets a string representation of type effectiveness for display
    /// </summary>
    public static string GetEffectivenessText(int effectiveness)
    {
        return effectiveness switch
        {
            >= 200 => "Super Effective!",
            > 100 => "Effective",
            100 => "Normal",
            > 0 => "Not Very Effective",
            0 => "No Effect",
            _ => "Normal"
        };
    }

    /// <summary>
    /// Checks if an attack type is super effective against defending types
    /// </summary>
    public static bool IsSuperEffective(PokemonType attackingType, params PokemonType[] defendingTypes)
    {
        return GetEffectiveness(attackingType, defendingTypes) >= 200;
    }

    /// <summary>
    /// Checks if an attack type is not very effective against defending types
    /// </summary>
    public static bool IsNotVeryEffective(PokemonType attackingType, params PokemonType[] defendingTypes)
    {
        var effectiveness = GetEffectiveness(attackingType, defendingTypes);
        return effectiveness > 0 && effectiveness < 100;
    }

    /// <summary>
    /// Checks if an attack type has no effect against defending types
    /// </summary>
    public static bool HasNoEffect(PokemonType attackingType, params PokemonType[] defendingTypes)
    {
        return GetEffectiveness(attackingType, defendingTypes) == 0;
    }
}
