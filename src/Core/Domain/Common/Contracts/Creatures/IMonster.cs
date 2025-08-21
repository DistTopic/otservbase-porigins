using Domain.Common.Contracts.Services;
using Domain.Common.Contracts.World;
using Domain.Creatures.Monster;

namespace Domain.Common.Contracts.Creatures;

public delegate void Born(IMonster monster, Location.Structs.Location location);
public delegate void MonsterSpawned(IMonster monster, Location.Structs.Location location, bool startup, bool artificial);

public delegate void MonsterChangeState(IMonster monster, MonsterState fromState, MonsterState toState);

public interface IMonster : IWalkableMonster, ICombatActor
{
    /// <summary>
    ///     Monster metadata
    /// </summary>
    IMonsterType Metadata { get; }

    /// <summary>
    ///     Pokemon level system (like pokedashpota)
    /// </summary>
    ushort Level { get; }
    
    /// <summary>
    ///     Pokemon boost system (like pokedashpota)
    /// </summary>
    ushort Boost { get; }

    /// <summary>
    ///     Monster spawn location
    /// </summary>
    public ISpawnPoint Spawn { get; }

    /// <summary>
    ///     Indicates whether monster born from spawn
    /// </summary>
    public bool BornFromSpawn => Spawn != null;

    /// <summary>
    ///     Monster state
    /// </summary>
    MonsterState State { get; }

    /// <summary>
    ///     Experience that monster can give
    /// </summary>
    uint Experience { get; }

    /// <summary>
    ///     Indicates that monster is in combat
    /// </summary>
    bool IsInCombat { get; }

    bool Defending { get; }

    /// <summary>
    ///     Indicates if monster is sleeping
    /// </summary>
    bool IsSleeping { get; }

    bool IsSummon { get; }
    bool IsHostile { get; }
    bool IsCurrentTargetUnreachable { get; }

    /// <summary>
    ///     Chance for this monster to be captured (0.0 to 1.0)
    /// </summary>
    float? CatchChance { get; }

    event Born OnWasBorn;
    event MonsterChangeState OnChangedState;

    void Reborn();

    /// <summary>
    ///     Select a target to attack
    /// </summary>
    void SelectTargetToAttack();

    /// <summary>
    ///     Executes defense action
    /// </summary>
    /// <returns>interval</returns>
    ushort Defend();

    void MoveAroundEnemy();
    void Sleep();

    /// <summary>
    ///     Monster yells a sentence
    /// </summary>
    void Yell();

    /// <summary>
    ///     Changes monster's state based on targets and condition
    /// </summary>
    void UpdateState();

    void Escape();
    void Born(Location.Structs.Location location);
    void Summon(ISummonService summonService);
    void PostAttack(MonsterCombatType type);

    /// <summary>
    /// Event fired when monster spawns (like PokeDashPota onSpawn)
    /// </summary>
    event MonsterSpawned OnSpawned;
}