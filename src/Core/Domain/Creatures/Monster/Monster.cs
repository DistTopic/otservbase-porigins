using Domain.Combat;
using Domain.Common;
using Domain.Common.Combat.Structs;
using Domain.Common.Contracts.Combat;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Inspection;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Services;
using Domain.Common.Contracts.World;
using Domain.Common.Creatures;
using Domain.Common.Enums;
using Domain.Common.Helpers;
using Domain.Common.Item;
using Domain.Common.Location;
using Domain.Common.Location.Structs;
using Domain.Common.Results;
using Domain.Creatures.Conditions.Enums;
using Domain.Creatures.Monster.Actions;
using Domain.Creatures.Monster.Combat;
using Domain.Creatures.Player;
using Domain.Pokemon;

namespace Domain.Creatures.Monster;

public class Monster : WalkableMonster, IMonster
{
    // TODO: Organize the variables and properties
    private readonly Dictionary<ICreature, ushort> _damages;
    private Dictionary<string, byte> _aliveSummons;
    private MonsterState _state;

    // Pokemon level system like pokedashpota
    public ushort Level { get; private set; }
    public ushort Boost { get; private set; }

    /// <summary>
    /// Gets the Pokemon types for this creature based on MonsterType configuration
    /// </summary>
    public IEnumerable<PokemonType> PokemonTypes
    {
        get
        {
            if (Metadata is MonsterType monsterType)
            {
                return monsterType.GetTypes();
            }
            return Enumerable.Empty<PokemonType>();
        }
    }

    /// <summary>
    /// Checks if this Pokemon has dual typing like in PokeDashPota
    /// </summary>
    public bool HasDualType
    {
        get
        {
            if (Metadata is MonsterType monsterType)
            {
                return monsterType.HasDualType;
            }
            return false;
        }
    }

    /// <summary>
    /// Gets type effectiveness against an attacking type (like PokeDashPota element system)
    /// </summary>
    /// <param name="attackingType">The type of the incoming attack</param>
    /// <returns>Effectiveness percentage (100 = normal, 200 = super effective, 50 = not very effective, 0 = no effect)</returns>
    public int GetTypeEffectiveness(PokemonType attackingType)
    {
        var types = PokemonTypes.ToArray();
        if (types.Length == 0) return 100; // Normal effectiveness if no types defined

        return PokemonTypeEffectiveness.GetEffectiveness(attackingType, types);
    }

    /// <summary>
    /// Checks if this Pokemon is weak to the given type
    /// </summary>
    public bool IsWeakTo(PokemonType attackingType)
    {
        return GetTypeEffectiveness(attackingType) >= 200;
    }

    /// <summary>
    /// Checks if this Pokemon resists the given type  
    /// </summary>
    public bool ResistsType(PokemonType attackingType)
    {
        var effectiveness = GetTypeEffectiveness(attackingType);
        return effectiveness > 0 && effectiveness < 100;
    }

    /// <summary>
    /// Checks if this Pokemon is immune to the given type
    /// </summary>
    public bool IsImmuneTo(PokemonType attackingType)
    {
        return GetTypeEffectiveness(attackingType) == 0;
    }

    /// <summary>
    /// Gets formatted type information for display
    /// </summary>
    public string GetTypeDisplayText()
    {
        var types = PokemonTypes.ToArray();
        if (types.Length == 0) return "Unknown Type";
        
        if (types.Length == 1)
        {
            return types[0].ToString();
        }
        
        return $"{types[0]}/{types[1]}";
    }

    /// <summary>
    /// Sets the Pokemon level and updates its properties
    /// </summary>
    public void SetPokemonLevel(ushort level, ushort boost = 0)
    {
        Level = Math.Max((ushort)1, level);
        Boost = boost;
        
        // Atualiza o nome do creature para refletir o level
        if (HasLevelDisplayEnabled())
        {
            RefreshClientProtocol();
        }
    }

    /// <summary>
    /// Checks if this creature should display level in name
    /// </summary>
    private bool HasLevelDisplayEnabled()
    {
        // Pokemon devem mostrar level no nome
        return Metadata.Name.Contains("pokemon") || 
               Metadata.Name.ToLower().Contains("poke") ||
               Level > 1; // Qualquer creature com level > 1
    }

    /// <summary>
    /// Forces a protocol refresh to update client display
    /// </summary>
    private void RefreshClientProtocol()
    {
        // Simplificada - apenas um placeholder
        // A atualização real acontece através do protocolo FormatCreatureNameWithLevel
        // quando o cliente solicita as informações do creature
    }

    public Monster(IMonsterType type, IMapTool mapTool, ISpawnPoint spawn) : base(type, mapTool)
    {
        if (type.IsNull()) return;

        Spawn = spawn;
        Direction = spawn?.Direction ?? Direction.North;

        State = MonsterState.Sleeping;
        Targets = new TargetList(this);
        
        // Default level and boost for regular monsters
        Level = 1;
        Boost = 0;
    }
    
    // Constructor with level and boost (like pokedashpota)
    public Monster(IMonsterType type, IMapTool mapTool, ISpawnPoint spawn, ushort level, ushort boost) : base(type, mapTool)
    {
        if (type.IsNull()) return;

        Spawn = spawn;
        Direction = spawn?.Direction ?? Direction.North;

        State = MonsterState.Sleeping;
        Targets = new TargetList(this);
        
        Level = level;
        Boost = boost;
    }

    /// <summary>
    /// Set speed for level scaling (Pokemon level system)
    /// </summary>
    public void SetScaledSpeed(ushort newSpeed)
    {
        Speed = newSpeed;
        RawSpeed = newSpeed;
    }

    private byte TargetDistance =>
        Metadata.Flags.TryGetValue(CreatureFlagAttribute.TargetDistance, out var targetDistance)
            ? (byte)targetDistance
            : (byte)1;

    protected override string InspectionText 
    {
        get
        {
            var baseText = Level > 1
                ? $"{IInspectionTextBuilder.GetArticle(Name)} {Name.ToLower()} [{Level}]{(Boost > 0 ? $" +{Boost}" : "")}"
                : $"{IInspectionTextBuilder.GetArticle(Name)} {Name.ToLower()}";

            // Add type information like PokeDashPota for Pokemon
            var types = PokemonTypes.ToArray();
            if (types.Length > 0)
            {
                var typeText = HasDualType ? $"{types[0]}/{types[1]}" : types[0].ToString();
                baseText += $" ({typeText} Type)";
            }

            return baseText + ".";
        }
    }
    protected override string CloseInspectionText => InspectionText;

    private bool KeepDistance => TargetDistance > 1;
    private MonsterCombatType[] Attacks => Metadata.Attacks;
    internal ICombatDefense[] Defenses => Metadata.Defenses;
    internal TargetList Targets { get; }
    public override bool CanAttackAnyTarget => Targets.CanAttackAnyTarget;
    public bool HasDistanceAttack => Metadata.HasDistanceAttack;

    public override FindPathParams PathSearchParams
    {
        get
        {
            var fpp = base.PathSearchParams;
            fpp.MaxTargetDist = TargetDistance;
            fpp.KeepDistance = TargetDistance > 1;
            if (TargetDistance <= 1)
                fpp.FullPathSearch = HasDistanceAttack;
            return fpp;
        }
    }

    public ushort Defense => Metadata.Defense;

    public MonsterState State
    {
        get => _state;
        private set
        {
            var oldState = _state;
            if (_state == value) return;
            _state = value;
            OnChangedState?.Invoke(this, oldState, value);
        }
    }

    public virtual void Born(Location location)
    {
        ResetHealthPoints();
        SetNewLocation(location);
        State = MonsterState.Sleeping;
        OnWasBorn?.Invoke(this, location);
        
        // Fire OnSpawned event (like PokeDashPota Monster:onSpawn)
        OnSpawned?.Invoke(this, location, false, false);
    }

    public void Reborn()
    {
        if (Spawn is null) return;
        ResetHealthPoints();
        SetNewLocation(Spawn.Location);
        State = MonsterState.Sleeping;
        OnWasBorn?.Invoke(this, Spawn.Location);
        
        // Fire OnSpawned event for respawn (startup = true)
        OnSpawned?.Invoke(this, Spawn.Location, true, false);
    }

    /// <summary>
    /// Protected method to allow derived classes to trigger OnSpawned event
    /// </summary>
    protected virtual void TriggerSpawnedEvent(Location location, bool startup, bool artificial)
    {
        OnSpawned?.Invoke(this, location, startup, artificial);
    }

    public override int DefendUsingShield(int attack)
        => MonsterDefend.DefendUsingShield(this, attack);

    public override int DefendUsingArmor(int attack)
        => MonsterDefend.DefendUsingArmor(this, attack);

    public override DamageResult TakeDamage(IThing enemy, CombatDamageList damages)
    {
        if (this is Summon.Summon { Master: IPlayer }) return base.TakeDamage(enemy, damages);

        if (enemy is Summon.Summon { Master: IPlayer } or IPlayer)
        {
            var damageResult = base.TakeDamage(enemy, damages);
            return damageResult;
        }

        return new DamageResult(damages, false);
    }

    public override ushort ArmorRating => Metadata.Armor;
    public override IOutfit Outfit { get; protected set; }
    public override ushort MinimumAttackPower => 0;
    public override bool UsingDistanceWeapon => TargetDistance > 1;
    public override ushort MaximumAttackPower { get; } = 100;
    public override ushort MaximumElementalAttackPower { get; }
    public ISpawnPoint Spawn { get; }

    public bool IsHostile => Metadata.HasFlag(CreatureFlagAttribute.Hostile);
    public bool IsCurrentTargetUnreachable => Targets.IsCurrentTargetUnreachable;

    public uint Experience => Metadata.Experience;
    public bool IsInCombat => State == MonsterState.InCombat;
    public bool IsSleeping => State == MonsterState.Sleeping;
    public bool Defending { get; private set; }
    public virtual bool IsSummon => false;
    public virtual float? CatchChance => Metadata.CatchChance;
    public override bool CanSeeInvisible => HasImmunity(Immunity.Invisibility); //todo: add invisibility flag
    public override bool CanBeSeen => false;

    public override BloodType BloodType => Metadata.Race switch
    {
        Race.Bood => BloodType.Blood,
        Race.Venom => BloodType.Slime,
        Race.Undead => BloodType.None,
        Race.Fire => BloodType.None,
        Race.Energy => BloodType.None,
        _ => BloodType.Blood
    };


    public override void SetAsEnemy(ICreature creature)
    {
        if (creature is not ICombatActor enemy) return;
        if (!(creature is Summon.Summon) && creature is IMonster { IsSummon: false }) return;
        if (creature is Summon.Summon summon && summon.Master.CreatureId == CreatureId) return;

        if (!enemy.CanBeAttacked) return;

        if (creature is IPlayer player && (
                player.Group.FlagIsEnabled(PlayerFlag.IgnoredByMonsters) ||
                player.Group.FlagIsEnabled(PlayerFlag.CannotBeAttacked))) return;

        var canSee = CanSee(creature.Location, (int)MapViewPort.MaxClientViewPortX + 1,
            (int)MapViewPort.MaxClientViewPortX + 1);

        if (State == MonsterState.Sleeping)
            Awake();

        if (IsDead || !canSee)
        {
            Targets.RemoveTarget(creature);
            return;
        }

        Targets.AddTarget(enemy);
    }

    public override bool CanSee(Location pos)
        => base.CanSee(pos, (int)MapViewPort.MaxClientViewPortX, (int)MapViewPort.MaxClientViewPortY, 1);

    public virtual void UpdateState()
    {
        TargetDetector.UpdateTargets(this, MapTool);

        if (!Targets.Any())
        {
            State = Cooldowns.Expired(CooldownType.Awaken) ? MonsterState.Sleeping : MonsterState.LookingForEnemy;
            return;
        }

        if (!CanAttackAnyTarget)
        {
            State = MonsterState.LookingForEnemy;
            return;
        }

        if (Metadata.Flags.TryGetValue(CreatureFlagAttribute.RunOnHealth, out var runOnHealth) &&
            runOnHealth >= HealthPoints)
        {
            State = MonsterState.Escaping;
            return;
        }

        State = MonsterState.InCombat;
    }

    public override bool IsThinking() => !IsSleeping;

    public void MoveAroundEnemy()
    {
        if (!Targets.TryGetTarget(AutoAttackTargetId, out var combatTarget)) return;

        if (!IsInPerfectPositionToCombat(combatTarget)) return;

        MoveAroundEnemy(combatTarget);
    }

    public virtual void SelectTargetToAttack()
    {
        if (Attacking && !Cooldowns.Cooldowns[CooldownType.TargetChange].Expired) return;

        TargetDetector.UpdateTargets(this, MapTool);
        var target = Targets.PossibleTargetToAttack;

        if (target is null) return;
        ChangeAttackTarget(target.Creature);
    }

    public void Sleep()
    {
        State = MonsterState.Sleeping;

        StopAttack();
        StopFollowing();
    }

    public void Escape() => MonsterEscape.Escape(this);
    public void Yell() => MonsterYell.Yell(this);

    public ushort Defend()
    {
        if (IsDead || Defenses == null || !Defenses.Any())
        {
            StopDefending();
            return default;
        }

        Defending = true;

        var defenseIndex = GameRandom.Random.Next(0, maxValue: Defenses.Length);
        var defense = Defenses[defenseIndex];

        if (defense.Chance < GameRandom.Random.Next(1, maxValue: 100))
            return defense.Interval; //can defend but lost his chance

        defense.Defend(this);

        return defense.Interval;
    }

    public void Summon(ISummonService summonService)
    {
        if (IsDead) return;
        if ((_aliveSummons?.Count ?? 0) >= Metadata.MaxSummons) return;

        foreach (var summon in Metadata.Summons)
        {
            if (!Cooldowns.Expired(summon)) continue;

            if (summon.Chance < GameRandom.Random.Next(0, maxValue: 100))
                continue;

            byte count = 0;
            var foundAliveSummon = _aliveSummons != null && _aliveSummons.TryGetValue(summon.Name, out count);

            if (foundAliveSummon && count >= summon.Max) continue;

            var createdSummon = summonService.Summon(this, summon.Name);
            if (createdSummon is null) continue;

            Cooldowns.Start(summon);

            AttachToSummonEvents(createdSummon);

            _aliveSummons ??= new Dictionary<string, byte>();

            if (foundAliveSummon) _aliveSummons[summon.Name] = (byte)(count + 1);
            else
                _aliveSummons.TryAdd(summon.Name, 1);
        }
    }

    [Obsolete]
    public override Result OnAttack(ICombatActor enemy, out CombatAttackResult[] combatAttacks)
    {
        throw new NotSupportedException(
            "Monsters cannot attack directly. Use the MonsterCombatService to handle attacks.");
    }

    public void PostAttack(MonsterCombatType type) => Cooldowns.Start(type.Id, type.Interval);

    public override Result CanAttack(CombatParameter combatParameter)
    {
        if (combatParameter.DamageType == DamageType.Melee && State == MonsterState.Escaping)
            return Result.Fail(InvalidOperation.NotPossible);

        if (!Cooldowns.Expired(combatParameter.CooldownId)) return Result.Fail(InvalidOperation.CannotAttackThatFast);

        return base.CanAttack(combatParameter);
    }

    public override void AddCondition(ICondition condition)
    {
        switch (condition.Type)
        {
            case ConditionType.Paralyze when HasImmunity(Immunity.Paralysis):
            case ConditionType.Drowning when HasImmunity(Immunity.Drown):
            case ConditionType.Electrified when HasImmunity(Immunity.Energy):
            case ConditionType.Burning when HasImmunity(Immunity.Fire):
            case ConditionType.Drunk when HasImmunity(Immunity.Drunkenness):
            case ConditionType.Poisoned when HasImmunity(Immunity.Earth):
            case ConditionType.Bleeding when HasImmunity(Immunity.Physical):
                return;
            default:
                base.AddCondition(condition);
                break;
        }
    }

    public void UpdateLastTargetChance()
    {
        if (!Cooldowns.Expired(CooldownType.TargetChange)) return;
        
        // Verificação de segurança para Pokemon/Monsters sem TargetChance configurado
        if (Metadata?.TargetChance?.Interval != null)
        {
            Cooldowns.Start(CooldownType.TargetChange, Metadata.TargetChance.Interval);
        }
        else
        {
            // Valor padrão para Pokemon/Monsters sem configuração específica
            Cooldowns.Start(CooldownType.TargetChange, 2000);
        }
    }

    protected void Awake()
    {
        State = MonsterState.Awake;
        Cooldowns.Start(CooldownType.Awaken, 10000);
    }

    public bool IsInPerfectPositionToCombat(CombatTarget target)
    {
        if (HasDistanceAttack && target.HasSightClear && !target.CanReachCreature && target.IsInRange(this))
            return true;

        if (KeepDistance)
        {
            if (target.Creature.Location.GetMaxSqmDistance(Location) == TargetDistance)
                return target.CanReachCreature;
        }
        else
        {
            if (target.Creature.Location.GetMaxSqmDistance(Location) <= TargetDistance)
                return target.CanReachCreature;
        }

        return false;
    }

    public override bool HasImmunity(Immunity immunity)
        => (Metadata.Immunities & (ushort)immunity) != 0;

    public override void OnWalkableCreatureDisappear(ICreature creature)
    {
        Targets.RemoveTarget(creature);
        SelectTargetToAttack();
    }

    public void StopDefending() => Defending = false;

    public override void Death(IThing by)
    {
        if (by is IPlayer player && ReferenceEquals(player.CurrentTarget, this))
            player.StopAttack();

        Dismiss();
        base.Death(by);
    }

    public override void Dismiss()
    {
        Targets?.Clear();
        StopDefending();
        base.Dismiss();
    }

    public override CombatDamage OnImmunityDefense(CombatDamage damage)
        => MonsterDefend.ImmunityDefend(this, damage);

    public override void OnDamage(IThing enemy, CombatDamageList damages)
        => ReduceHealth(damages.TotalDamage.HealthDamage);

    protected void ChangeAttackTarget(ICreature creature)
    {
        Follow(creature);
        SetAttackTarget(creature);
        UpdateLastTargetChance();
    }

    #region Summon Event Attachment

    private void AttachToSummonEvents(IMonster monster)
        => monster.OnDeath += OnSummonDie;

    private void OnSummonDie(ICombatActor creature, IThing by)
    {
        creature.OnDeath -= OnSummonDie;
        if (!_aliveSummons.TryGetValue(creature.Name, out var count)) return;

        if (count == 1)
        {
            _aliveSummons.Remove(creature.Name);
            return;
        }

        _aliveSummons[creature.Name] = (byte)(count - 1);
    }

    public override bool IsHostileTo(ICombatActor enemy)
        => enemy is not IMonster && IsHostile;

    #endregion

    #region Events

    public event Born OnWasBorn;
    public event MonsterChangeState OnChangedState;
    public event MonsterSpawned OnSpawned;

    #endregion
}