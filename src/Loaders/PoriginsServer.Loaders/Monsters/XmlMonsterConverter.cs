using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;
using Domain.Common.Combat.Structs;
using Domain.Common.Contracts.Combat;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.DataStores;
using Domain.Common.Creatures;
using Domain.Common.Enums;
using Domain.Common.Item;
using Domain.Common.Location.Structs;
using Domain.Creatures;
using Domain.Creatures.Monster;
using Domain.Creatures.Monster.Actions;
using Domain.Creatures.Monster.Summon;
using PoriginsServer.Loaders.Monsters.Converters;

namespace PoriginsServer.Loaders.Monsters;

public class XmlMonsterConverter
{
    private readonly IItemTypeStore _itemTypeStore;

    public XmlMonsterConverter(IItemTypeStore itemTypeStore)
    {
        _itemTypeStore = itemTypeStore;
    }

    public IMonsterType Convert(XElement monsterElement, string monsterName)
    {
        var name = monsterElement.Attribute("name")?.Value ?? monsterName;
        var nameDescription = monsterElement.Attribute("nameDescription")?.Value ?? $"a {name.ToLower()}";
        
        // Parse races (Pokemon types) - supporting both old and new systems
        var race = ParseRace(monsterElement.Attribute("race")?.Value);
        var race2 = ParseRace(monsterElement.Attribute("race2")?.Value);
        
        // Parse Pokemon types (new system)
        var primaryType = ParsePokemonType(monsterElement.Attribute("type1")?.Value ?? monsterElement.Attribute("race")?.Value);
        var secondaryType = ParsePokemonType(monsterElement.Attribute("type2")?.Value ?? monsterElement.Attribute("race2")?.Value);
        
        var experience = uint.Parse(monsterElement.Attribute("experience")?.Value ?? "0");
        var speed = ushort.Parse(monsterElement.Attribute("speed")?.Value ?? "100");
        var manaCost = ushort.Parse(monsterElement.Attribute("manacost")?.Value ?? "0");

        // Parse level range
        var levelElement = monsterElement.Element("level");
        var minLevel = levelElement?.Attribute("min") != null ? ushort.Parse(levelElement.Attribute("min").Value) : (ushort)1;
        var maxLevel = levelElement?.Attribute("max") != null ? ushort.Parse(levelElement.Attribute("max").Value) : (ushort)1;

        // Parse health
        var healthElement = monsterElement.Element("health");
        var maxHealth = healthElement?.Attribute("max") != null ? uint.Parse(healthElement.Attribute("max").Value) : 100u;

        // Parse look/outfit
        var lookElement = monsterElement.Element("look");
        var lookType = lookElement?.Attribute("type") != null ? ushort.Parse(lookElement.Attribute("type").Value) : (ushort)0;
        var corpseId = lookElement?.Attribute("corpse") != null ? ushort.Parse(lookElement.Attribute("corpse").Value) : (ushort)0;

        // Create Look dictionary for the main system
        var look = new Dictionary<LookType, ushort>
        {
            [LookType.Type] = lookType,
            [LookType.Corpse] = corpseId
        };

        // Add head, body, legs, feet if present
        if (lookElement?.Attribute("head") != null)
            look[LookType.Head] = ushort.Parse(lookElement.Attribute("head").Value);
        if (lookElement?.Attribute("body") != null)
            look[LookType.Body] = ushort.Parse(lookElement.Attribute("body").Value);
        if (lookElement?.Attribute("legs") != null)
            look[LookType.Legs] = ushort.Parse(lookElement.Attribute("legs").Value);
        if (lookElement?.Attribute("feet") != null)
            look[LookType.Feet] = ushort.Parse(lookElement.Attribute("feet").Value);

        // Parse flags
        var flags = ParseFlags(monsterElement.Element("flags"));

        // Parse attacks
        var attacks = ParseAttacks(monsterElement.Element("attacks"));

        // Parse defenses  
        var defenses = ParseDefenses(monsterElement.Element("defenses"));

        // Parse resistances/immunities
        var resistances = ParseResistances(monsterElement.Element("elements"));
        var immunities = ParseImmunities(monsterElement.Element("immunities"));

        // Parse voices
        var voices = ParseVoices(monsterElement.Element("voices"));

        // Parse loot
        var loot = ParseLoot(monsterElement.Element("loot"));

        // Parse Pokemon-specific data
        var moves = ParseMoves(monsterElement.Element("moves"));
        var evolutions = ParseEvolutions(monsterElement.Element("evolutions"));

        // Convert Pokemon moves to attacks for combat system compatibility
        // This is essential for Pokemon combat to work like PokeDashPota
        if (moves.Count > 0)
        {
            var convertedAttacks = ConvertMovesToAttacks(moves);
            attacks.AddRange(convertedAttacks);
        }

        // Convert XmlAttacks to MonsterCombatType array for the combat system
        var combatAttacks = ConvertAttacksToCombatTypes(attacks);

        // Calculate element effectiveness map like PokeDashPota
        var elementEffectiveness = new Dictionary<DamageType, int>();
        if (primaryType.HasValue)
        {
            var types = secondaryType.HasValue 
                ? new[] { primaryType.Value, secondaryType.Value }
                : new[] { primaryType.Value };
            elementEffectiveness = Domain.Pokemon.PokemonTypeEffectiveness.ConvertToElementMap(types);
        }

        // Create MonsterType
        var monsterType = new MonsterType
        {
            Name = name,
            NameDescription = nameDescription,
            Race2 = race2,
            PrimaryType = primaryType,
            SecondaryType = secondaryType,
            ElementEffectiveness = elementEffectiveness,
            Experience = experience,
            Speed = speed,
            ManaCost = manaCost,
            MinLevel = minLevel,
            MaxLevel = maxLevel,
            MaxHealth = maxHealth,
            Look = look,
            LookType = lookType,
            CorpseId = corpseId,
            XmlFlags = flags,
            XmlAttacks = attacks,
            Attacks = combatAttacks, // Set the processed attacks for combat system
            XmlDefenses = defenses,
            Defenses = new ICombatDefense[0], // Initialize empty defenses array to prevent null reference
            Resistances = resistances,
            XmlImmunities = immunities,
            XmlVoices = voices,
            XmlLoot = loot,
            Loot = MonsterLootConverter.Convert(loot, _itemTypeStore), // Convert XmlLoot to Loot
            Moves = moves,
            Evolutions = evolutions
        };

        return monsterType;
    }

    private CreatureRace ParseRace(string raceStr)
    {
        if (string.IsNullOrEmpty(raceStr)) return CreatureRace.None;

        return raceStr.ToLower() switch
        {
            "fire" => CreatureRace.Fire,
            "water" => CreatureRace.Water,
            "grass" => CreatureRace.Grass,
            "electric" => CreatureRace.Electric,
            "psychic" => CreatureRace.Psychic,
            "ice" => CreatureRace.Ice,
            "dragon" => CreatureRace.Dragon,
            "dark" => CreatureRace.Dark,
            "fighting" => CreatureRace.Fighting,
            "poison" => CreatureRace.Poison,
            "ground" => CreatureRace.Ground,
            "flying" => CreatureRace.Flying,
            "bug" => CreatureRace.Bug,
            "rock" => CreatureRace.Rock,
            "ghost" => CreatureRace.Ghost,
            "steel" => CreatureRace.Steel,
            "fairy" => CreatureRace.Fairy,
            "normal" => CreatureRace.Normal,
            "none" => CreatureRace.None,
            _ => CreatureRace.Normal
        };
    }

    /// <summary>
    /// Parses Pokemon type from XML attribute - supports PokeDashPota style type definitions
    /// </summary>
    private PokemonType? ParsePokemonType(string typeStr)
    {
        if (string.IsNullOrEmpty(typeStr)) return null;

        return typeStr.ToLower() switch
        {
            "normal" => PokemonType.Normal,
            "fire" => PokemonType.Fire,
            "water" => PokemonType.Water,
            "electric" => PokemonType.Electric,
            "grass" => PokemonType.Grass,
            "ice" => PokemonType.Ice,
            "fighting" => PokemonType.Fighting,
            "poison" => PokemonType.Poison,
            "ground" => PokemonType.Ground,
            "flying" => PokemonType.Flying,
            "psychic" => PokemonType.Psychic,
            "bug" => PokemonType.Bug,
            "rock" => PokemonType.Rock,
            "ghost" => PokemonType.Ghost,
            "dragon" => PokemonType.Dragon,
            "dark" => PokemonType.Dark,
            "steel" => PokemonType.Steel,
            "fairy" => PokemonType.Fairy,
            "none" => null,
            _ => null
        };
    }

    private Dictionary<string, object> ParseFlags(XElement flagsElement)
    {
        var flags = new Dictionary<string, object>();
        
        if (flagsElement == null) return flags;

        foreach (var flag in flagsElement.Elements("flag"))
        {
            var name = flag.Attribute("name")?.Value;
            var value = flag.Attribute("value")?.Value ?? "1";
            
            if (!string.IsNullOrEmpty(name))
            {
                // Try to parse as different types
                // XML often uses "1"/"0" for boolean, so handle that case
                if (value == "1")
                    flags[name] = true;
                else if (value == "0") 
                    flags[name] = false;
                else if (bool.TryParse(value, out var boolValue))
                    flags[name] = boolValue;
                else if (int.TryParse(value, out var intValue))
                    flags[name] = intValue;
                else
                    flags[name] = value;
            }
        }

        return flags;
    }

    private List<MonsterAttack> ParseAttacks(XElement attacksElement)
    {
        var attacks = new List<MonsterAttack>();
        
        if (attacksElement == null) return attacks;

        foreach (var attackElement in attacksElement.Elements("attack"))
        {
            var attack = new MonsterAttack
            {
                Name = attackElement.Attribute("name")?.Value ?? "melee",
                Interval = ParseIntOrDefault(attackElement.Attribute("interval")?.Value, 2000),
                Chance = ParseIntOrDefault(attackElement.Attribute("chance")?.Value, 100),
                Range = ParseIntOrDefault(attackElement.Attribute("range")?.Value, 1),
                MinDamage = ParseIntOrDefault(attackElement.Attribute("min")?.Value, 0),
                MaxDamage = ParseIntOrDefault(attackElement.Attribute("max")?.Value, 0),
                Target = (attackElement.Attribute("target")?.Value ?? "0") == "1"
            };
            
            attacks.Add(attack);
        }

        return attacks;
    }

    private List<MonsterDefense> ParseDefenses(XElement defensesElement)
    {
        var defenses = new List<MonsterDefense>();
        
        if (defensesElement == null) return defenses;

        var armor = ParseIntOrDefault(defensesElement.Attribute("armor")?.Value, 0);
        var defense = ParseIntOrDefault(defensesElement.Attribute("defense")?.Value, 0);

        if (armor > 0 || defense > 0)
        {
            defenses.Add(new MonsterDefense
            {
                Armor = armor,
                Defense = defense
            });
        }

        return defenses;
    }

    private Dictionary<string, int> ParseResistances(XElement elementsElement)
    {
        var resistances = new Dictionary<string, int>();
        
        if (elementsElement == null) return resistances;

        foreach (var element in elementsElement.Elements())
        {
            var name = element.Name.LocalName;
            var value = ParseIntOrDefault(element.Attribute("value")?.Value, 0);
            resistances[name] = value;
        }

        return resistances;
    }

    private Dictionary<string, bool> ParseImmunities(XElement immunitiesElement)
    {
        var immunities = new Dictionary<string, bool>();
        
        if (immunitiesElement == null) return immunities;

        foreach (var immunity in immunitiesElement.Elements())
        {
            var name = immunity.Name.LocalName;
            immunities[name] = true;
        }

        return immunities;
    }

    private List<string> ParseVoices(XElement voicesElement)
    {
        var voices = new List<string>();
        
        if (voicesElement == null) return voices;

        foreach (var voice in voicesElement.Elements("voice"))
        {
            var sentence = voice.Attribute("sentence")?.Value;
            if (!string.IsNullOrEmpty(sentence))
            {
                voices.Add(sentence);
            }
        }

        return voices;
    }

    private List<MonsterLoot> ParseLoot(XElement lootElement)
    {
        var loot = new List<MonsterLoot>();
        
        if (lootElement == null) return loot;

        foreach (var item in lootElement.Elements("item"))
        {
            var lootItem = new MonsterLoot
            {
                ItemName = item.Attribute("name")?.Value ?? "",
                Chance = ParseIntOrDefault(item.Attribute("chance")?.Value, 100),
                CountMax = ParseIntOrDefault(item.Attribute("countmax")?.Value, 1)
            };
            
            loot.Add(lootItem);
        }

        return loot;
    }

    private List<PokemonMove> ParseMoves(XElement movesElement)
    {
        var moves = new List<PokemonMove>();
        
        if (movesElement == null) return moves;

        foreach (var move in movesElement.Elements("move"))
        {
            var pokemonMove = new PokemonMove
            {
                Name = move.Attribute("name")?.Value ?? "",
                Interval = ParseIntOrDefault(move.Attribute("interval")?.Value, 3000),
                IsTarget = (move.Attribute("isTarget")?.Value ?? "0") == "1",
                Range = ParseIntOrDefault(move.Attribute("range")?.Value, 1)
            };
            
            moves.Add(pokemonMove);
        }

        return moves;
    }

    private List<PokemonEvolution> ParseEvolutions(XElement evolutionsElement)
    {
        var evolutions = new List<PokemonEvolution>();
        
        if (evolutionsElement == null) return evolutions;

        foreach (var evolution in evolutionsElement.Elements("evolution"))
        {
            var pokemonEvolution = new PokemonEvolution
            {
                Name = evolution.Attribute("name")?.Value ?? "",
                Level = ParseIntOrDefault(evolution.Attribute("level")?.Value, 1),
                Chance = ParseIntOrDefault(evolution.Attribute("chance")?.Value, 100),
                ItemName = evolution.Attribute("itemName")?.Value ?? "",
                Count = ParseIntOrDefault(evolution.Attribute("count")?.Value, 1)
            };
            
            evolutions.Add(pokemonEvolution);
        }

        return evolutions;
    }

    /// <summary>
    /// Helper method to parse int values that might be "none" or other special strings
    /// </summary>
    private int ParseIntOrDefault(string value, int defaultValue)
    {
        if (string.IsNullOrEmpty(value) || value.Equals("none", StringComparison.OrdinalIgnoreCase))
        {
            return defaultValue;
        }

        if (int.TryParse(value, out var result))
        {
            return result;
        }

        return defaultValue;
    }

    /// <summary>
    /// Converts Pokemon moves to MonsterAttacks for combat system compatibility
    /// This ensures Pokemon can use their moves in combat like PokeDashPota
    /// </summary>
    private List<MonsterAttack> ConvertMovesToAttacks(List<PokemonMove> moves)
    {
        var attacks = new List<MonsterAttack>();

        foreach (var move in moves)
        {
            var attack = new MonsterAttack
            {
                Name = move.Name,
                Interval = move.Interval,
                Chance = 40, // Default chance like PokeDashPota
                Range = move.Range,
                Target = move.IsTarget,
                MinDamage = 0, // Will be calculated by spell
                MaxDamage = 0  // Will be calculated by spell
            };
            
            attacks.Add(attack);
        }

        return attacks;
    }

    /// <summary>
    /// Converts MonsterAttack list to MonsterCombatType array for the combat system
    /// This bridges the XML configuration with the actual combat mechanics
    /// </summary>
    private MonsterCombatType[] ConvertAttacksToCombatTypes(List<MonsterAttack> xmlAttacks)
    {
        var combatTypes = new List<MonsterCombatType>();

        foreach (var attack in xmlAttacks)
        {
            var combatType = new MonsterCombatType
            {
                AttackChance = (byte)attack.Chance,
                Interval = (uint)attack.Interval,
                NeedTarget = attack.Target,
                Spell = null, // Will be resolved at runtime by MonsterCombatService
                CombatParameter = CreateBasicCombatParameter(attack)
            };

            combatTypes.Add(combatType);
        }

        return combatTypes.ToArray();
    }

    /// <summary>
    /// Creates a basic CombatParameter for monster attacks
    /// </summary>
    private CombatParameter CreateBasicCombatParameter(MonsterAttack attack)
    {
        return new CombatParameter
        {
            DamageType = DamageType.Physical, // Default damage type
            MinDamage = (ushort)Math.Max(0, attack.MinDamage),
            MaxDamage = (ushort)Math.Max(0, attack.MaxDamage),
            Range = (byte?)attack.Range,
            // Other properties will use defaults
        };
    }
}
