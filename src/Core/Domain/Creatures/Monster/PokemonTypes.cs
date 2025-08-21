namespace Domain.Creatures.Monster;

/// <summary>
/// Represents a Pokemon move with combat properties
/// </summary>
public class PokemonMove
{
    public string Name { get; set; } = "";
    public int Interval { get; set; }
    public bool IsTarget { get; set; }
    public int Range { get; set; }
}

/// <summary>
/// Represents a Pokemon evolution requirement
/// </summary>
public class PokemonEvolution
{
    public string Name { get; set; } = "";
    public int Level { get; set; }
    public int Chance { get; set; }
    public string ItemName { get; set; } = "";
    public int Count { get; set; }
}

/// <summary>
/// Represents a monster attack from XML configuration
/// </summary>
public class MonsterAttack
{
    public string Name { get; set; } = "";
    public int Interval { get; set; }
    public int Chance { get; set; }
    public int Range { get; set; }
    public int MinDamage { get; set; }
    public int MaxDamage { get; set; }
    public bool Target { get; set; }
}

/// <summary>
/// Represents a monster defense from XML configuration
/// </summary>
public class MonsterDefense
{
    public int Armor { get; set; }
    public int Defense { get; set; }
}

/// <summary>
/// Represents a monster loot item from XML configuration
/// </summary>
public class MonsterLoot
{
    public string ItemName { get; set; } = "";
    public int Chance { get; set; }
    public int CountMax { get; set; }
}
