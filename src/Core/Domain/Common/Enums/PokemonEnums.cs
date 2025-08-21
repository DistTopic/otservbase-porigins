namespace Domain.Common.Enums;

public enum PokemonGender : byte
{
    Genderless = 0,
    Male = 1,
    Female = 2
}

public enum PokemonType
{
    Normal,
    Fire,
    Water,
    Electric,
    Grass,
    Ice,
    Fighting,
    Poison,
    Ground,
    Flying,
    Psychic,
    Bug,
    Rock,
    Ghost,
    Dragon,
    Dark,
    Steel,
    Fairy
}

public enum PokemonNature
{
    Hardy,      // Neutral
    Lonely,     // +Attack, -Defense
    Brave,      // +Attack, -Speed
    Adamant,    // +Attack, -Special Attack
    Naughty,    // +Attack, -Special Defense
    Bold,       // +Defense, -Attack
    Docile,     // Neutral
    Relaxed,    // +Defense, -Speed
    Impish,     // +Defense, -Special Attack
    Lax,        // +Defense, -Special Defense
    Timid,      // +Speed, -Attack
    Hasty,      // +Speed, -Defense
    Serious,    // Neutral
    Jolly,      // +Speed, -Special Attack
    Naive,      // +Speed, -Special Defense
    Modest,     // +Special Attack, -Attack
    Mild,       // +Special Attack, -Defense
    Quiet,      // +Special Attack, -Speed
    Bashful,    // Neutral
    Rash,       // +Special Attack, -Special Defense
    Calm,       // +Special Defense, -Attack
    Gentle,     // +Special Defense, -Defense
    Sassy,      // +Special Defense, -Speed
    Careful,    // +Special Defense, -Special Attack
    Quirky      // Neutral
}

public enum PokemonMoveCategory
{
    Physical,
    Special,
    Status
}

public enum PokemonGrowthRate
{
    Erratic,
    Fast,
    MediumFast,
    MediumSlow,
    Slow,
    Fluctuating
}
