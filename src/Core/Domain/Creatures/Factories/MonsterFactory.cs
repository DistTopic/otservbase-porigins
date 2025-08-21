using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.World;
using Domain.Common.Location.Structs;
using Domain.Creatures.Monster;
using Domain.Creatures.Monster.Summon;
using Serilog;

namespace Domain.Creatures.Factories;

public class MonsterFactory : IMonsterFactory
{
    private readonly ILogger _logger;
    private readonly IMapTool _mapTool;
    private readonly IMonsterTypeStore _monsterTypeStore;

    public MonsterFactory(IMonsterTypeStore monsterTypeStore,
        ILogger logger, IMapTool mapTool)
    {
        _monsterTypeStore = monsterTypeStore;

        _logger = logger;
        _mapTool = mapTool;
        Instance = this;
    }

    public static IMonsterFactory Instance { get; private set; }

    /// <summary>
    /// Creates a monster with random level like pokedashpota
    /// </summary>
    public IMonster CreateMonster(string name, Location location, ISpawnPoint spawn = null)
    {
        if (!_monsterTypeStore.TryGetValue(name, out var monsterType))
        {
            _logger.Warning("Monster type '{Name}' not found", name);
            return null;
        }

        // Generate random level like pokedashpota from MonsterType XML data
        var random = new Random();
        var minLevel = (monsterType as Monster.MonsterType)?.MinLevel ?? 1;
        var maxLevel = (monsterType as Monster.MonsterType)?.MaxLevel ?? 1;
        var level = (ushort)random.Next(minLevel, maxLevel + 1);
        var boost = (ushort)0; // Can be random boost later

        return CreateMonsterWithLevel(name, location, level, boost, spawn);
    }

    /// <summary>
    /// Creates a monster with specific level and boost like pokedashpota createMonster function
    /// </summary>
    public IMonster CreateMonsterWithLevel(string name, Location location, ushort level, ushort boost, ISpawnPoint spawn = null)
    {
        if (!_monsterTypeStore.TryGetValue(name, out var monsterType))
        {
            _logger.Warning("Monster type '{Name}' not found", name);
            return null;
        }

        var monster = new Monster.Monster(monsterType, _mapTool, spawn, level, boost);
        
        // Scale health based on level like pokedashpota
        var scaledHealth = ScaleHealthByLevel(monsterType.MaxHealth, level);
        monster.MaxHealthPoints = scaledHealth;
        monster.HealthPoints = scaledHealth;

        // Scale speed based on level
        var scaledSpeed = ScaleSpeedByLevel(monsterType.Speed, level);
        monster.SetScaledSpeed(scaledSpeed);

        // Set location
        monster.SetNewLocation(location);

        _logger.Debug("Created {Name} at level {Level} with boost {Boost} (HP: {Health}, Speed: {Speed})", 
            name, level, boost, scaledHealth, scaledSpeed);

        return monster;
    }

    public IMonster CreateSummon(string name, ICreature master)
    {
        var result = _monsterTypeStore.TryGetValue(name, out var monsterType);
        if (result == false)
        {
            _logger.Warning("Given monster name: {Name} is not loaded", name);
            return null;
        }

        IMonster monster = new Summon(monsterType, _mapTool, master);

        return monster;
    }

    public IMonster CreateSummon(string name, ICreature master, ushort level, ushort boost)
    {
        var result = _monsterTypeStore.TryGetValue(name, out var monsterType);
        if (result == false)
        {
            _logger.Warning("Given monster name: {Name} is not loaded", name);
            return null;
        }

        IMonster monster = new Summon(monsterType, _mapTool, master, level, boost);

        return monster;
    }

    public IMonster Create(string name, ISpawnPoint spawn = null)
    {
        var result = _monsterTypeStore.TryGetValue(name, out var monsterType);
        if (result == false)
        {
            _logger.Warning("Given monster name: {Name} is not loaded", name);
            return null;
        }

        // Generate random level for wild Pokemon like pokedashpota from XML data
        var minLevel = (monsterType as Monster.MonsterType)?.MinLevel ?? 1;
        var maxLevel = (monsterType as Monster.MonsterType)?.MaxLevel ?? 25;
        
        var random = new Random();
        var level = (ushort)random.Next(minLevel, maxLevel + 1);
        var boost = (ushort)0; // Wild Pokemon don't have boost initially
        
        _logger.Debug("Creating wild monster '{Name}' with level {Level} (range: {MinLevel}-{MaxLevel})", 
            name, level, minLevel, maxLevel);
        
        var monster = new Monster.Monster(monsterType, _mapTool, spawn, level, boost);
        
        // Scale health and speed based on level
        var scaledHealth = ScaleHealthByLevel(monsterType.MaxHealth, level);
        monster.MaxHealthPoints = scaledHealth;
        monster.HealthPoints = scaledHealth;

        // Scale speed based on level (note: we may need reflection for this)
        var scaledSpeed = ScaleSpeedByLevel(monsterType.Speed, level);
        monster.SetScaledSpeed(scaledSpeed);
        
        return monster;
    }

    /// <summary>
    /// Scale health by level similar to pokedashpota formula
    /// </summary>
    private uint ScaleHealthByLevel(uint baseHealth, ushort level)
    {
        if (level <= 1) return baseHealth;
        
        // Scale health by level with diminishing returns
        var scaleFactor = 1.0 + ((level - 1) * 0.1); // 10% per level
        return (uint)(baseHealth * scaleFactor);
    }

    /// <summary>
    /// Scale speed by level similar to pokedashpota formula
    /// </summary>
    private ushort ScaleSpeedByLevel(ushort baseSpeed, ushort level)
    {
        if (level <= 1) return baseSpeed;
        
        // Slight speed increase with level
        var scaleFactor = 1.0 + ((level - 1) * 0.02); // 2% per level
        return (ushort)(baseSpeed * scaleFactor);
    }

    public bool TryGetMonsterType(string name, out IMonsterType monsterType)
    {
        return _monsterTypeStore.TryGetValue(name, out monsterType);
    }
}