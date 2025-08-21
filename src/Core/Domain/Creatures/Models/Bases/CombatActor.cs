using Domain.Combat;
using Domain.Combat.Validation;
using Domain.Common;
using Domain.Common.Combat;
using Domain.Common.Combat.Structs;
using Domain.Common.Contracts;
using Domain.Common.Contracts.Combat.Attacks;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types.Usable;
using Domain.Common.Contracts.World;
using Domain.Common.Contracts.World.Tiles;
using Domain.Common.Creatures;
using Domain.Common.Helpers;
using Domain.Common.Item;
using Domain.Common.Location;
using Domain.Common.Location.Structs;
using Domain.Common.Results;
using Domain.Common.Services;
using Domain.Common.Texts;
using Domain.Creatures.Conditions.Enums;
using Domain.Creatures.Events;
using Domain.Creatures.Models.Bases.Events;
using Domain.Creatures.Monster.Loot;
using Domain.Creatures.Player;
using System.Linq;

namespace Domain.Creatures.Models.Bases;

public abstract class CombatActor : WalkableCreature, ICombatActor
{
    private const byte BLOCK_LIMIT = 2;

    private byte _blockCount;

    protected CombatActor(ICreatureType type, IMapTool mapTool, IOutfit outfit = null, uint healthPoints = 0) : base(
        type, mapTool, outfit,
        healthPoints)
    {
    }

    public bool IsShieldDefenseEnabled { get; private set; } = true;
    public byte DamageReceivedPercentage { get; private set; }

    public DamageRecordList ReceivedDamages { get; } = new();

    public abstract int DefendUsingShield(int attack);
    public abstract int DefendUsingArmor(int attack);

    public virtual void AddCondition(ICondition condition)
    {
        switch (condition.Type)
        {
            case ConditionType.Haste:
                Conditions.TryGetValue(ConditionType.Paralyze, out var paralyzeCondition);
                paralyzeCondition?.End();
                break;
            case ConditionType.Paralyze:
                Conditions.TryGetValue(ConditionType.Haste, out var hasteCondition);
                hasteCondition?.End();
                break;
        }

        var result = Conditions.TryAdd(condition.Type, condition);
        condition.Start(this);
        if (result == false) return;

        EventAggregator.Publish(new CreatureConditionAddedEvent(this, condition));
    }

    public void RemoveCondition(ICondition condition)
    {
        Conditions.Remove(condition.Type);
        EventAggregator.Publish(new CreatureConditionRemovedEvent(this, condition));
    }

    public void DisableCondition(ConditionType type)
    {
        if (!Conditions.TryGetValue(type, out var condition)) return;

        condition.Disable();
        EventAggregator.Publish(new CreatureConditionRemovedEvent(this, condition));
    }

    public void EnableCondition(ConditionType type)
    {
        if (!Conditions.TryGetValue(type, out var condition)) return;

        condition.Enable();
        EventAggregator.Publish(new CreatureConditionAddedEvent(this, condition));
    }

    public void RemoveCondition(ConditionType type)
    {
        if (Conditions.Remove(type, out var condition) is false) return;
        EventAggregator.Publish(new CreatureConditionRemovedEvent(this, condition));
    }

    public bool HasCondition(ConditionType type, out ICondition condition)
    {
        return Conditions.TryGetValue(type, out condition) && !condition.IsDisabled;
    }

    public bool HasCondition(ConditionType type)
    {
        return Conditions.TryGetValue(type, out var condition) && !condition.IsDisabled;
    }

    public ICondition GetCondition(ConditionType type)
    {
        Conditions.TryGetValue(type, out var condition);
        return condition;
    }

    public void ResetHealthPoints()
    {
        Heal((ushort)MaxHealthPoints, this);
    }

    public virtual void GainExperience(long exp)
    {
        OnGainedExperience?.Invoke(this, exp);
    }

    public virtual void LoseExperience(long exp)
    {
        OnLoseExperience?.Invoke(this, exp);
    }

    public override void OnMoved(IDynamicTile fromTile, IDynamicTile toTile, ICylinderSpectator[] spectators)
    {
        base.OnMoved(fromTile, toTile, spectators);
        
        // Pokemon battle system: Handle summon teleportation like Pokedashpota
        HandleSummonTeleportation(toTile.Location);
        
        if (CurrentTarget is null) return;

        if (AttackValidation.CanAttack(this, CurrentTarget as ICombatActor).Failed) StopAttack();
    }

    public virtual CombatDamage ReduceDamage(CombatDamage attack)
    {
        int damage = attack.Damage;

        damage += damage * DamageReceivedPercentage / 100;

        if (CanBlock(attack.Type))
        {
            damage = DefendUsingShield(damage);

            if (damage <= 0)
            {
                damage = 0;

                Block();
                OnBlockedAttack?.Invoke(this, BlockType.Shield);
                attack.SetNewDamage((ushort)damage);
                return attack;
            }
        }

        if (!attack.IsElementalDamage)
        {
            damage = DefendUsingArmor(damage);

            if (damage <= 0)
            {
                damage = 0;
                OnBlockedAttack?.Invoke(this, BlockType.Armor);
            }
        }

        attack.SetNewDamage((ushort)damage);

        if (attack.Damage <= 0) return attack;

        attack = OnImmunityDefense(attack);

        if (attack.Damage <= 0) OnBlockedAttack?.Invoke(this, BlockType.Armor);

        return attack;
    }

    public void StopAttack(bool force = false)
    {
        if (force is false && !Attacking) return;

        StopFollowing();
        CurrentTarget = null;
        OnStoppedAttack?.Invoke(this);
    }

    public virtual bool Attack(ICreature creature, IUsableAttackOnCreature item)
    {
        if (creature is not ICombatActor enemy || enemy.IsDead || IsDead || !CanSee(creature.Location) ||
            creature.Equals(this) || creature.IsInvisible)
        {
            StopAttack();
            return false;
        }

        if (creature.Tile.ProtectionZone || Tile.ProtectionZone)
        {
            OperationFailService.Send(CreatureId, TextConstants.NOT_PERMITTED_IN_PROTECTION_ZONE);
            return false;
        }

        if (item.NeedTarget && MapTool.SightClearChecker?.Invoke(Location, enemy.Location, true) == false)
        {
            OperationFailService.Send(CreatureId, "You cannot throw there.");
            return false;
        }

        if (!item.Use(this, creature, out var combat)) return false;
        
        // Pokemon battle system: Only fire OnAttackEnemy event if not a player with Pokemon
        var shouldFireEvent = true;
        if (this is IPlayer player && player.Summons.Any())
        {
            shouldFireEvent = false; // Players with Pokemon should not fire attack events
        }

        if (shouldFireEvent)
        {
            OnAttackEnemy?.Invoke(this, enemy, new[] { combat });
        }

        return true;
    }

    public virtual Result CanAttack(CombatParameter combatParameter)
    {
        if (IsDead) return Result.Fail(InvalidOperation.CreatureIsDead);

        if (combatParameter.CooldownType is not CooldownType.None && !Cooldowns.Expired(combatParameter.CooldownType))
            return Result.Fail(InvalidOperation.CannotAttackThatFast);

        if (this is IPlayer player && player.Group.FlagIsEnabled(PlayerFlag.IgnoreProtectionZone))
            return Result.Success;

        if (Tile?.ProtectionZone ?? false)
            return Result.Fail(InvalidOperation.CannotAttackWhileInProtectionZone);

        return Result.Success;
    }

    public DamageResult TakeDamage(IThing enemy, CombatDamage damages)
    {
        return TakeDamage(enemy, new CombatDamageList(damages));
    }

    public virtual Result Attack(ICombatActor enemy)
    {
        var canAttackResult = AttackValidation.CanAttack(this, enemy);
        if (canAttackResult.Failed)
        {
            StopAttack();
            return canAttackResult;
        }

        if (!Cooldowns.Expired(CooldownType.WeaponAttack)) return Result.Fail(InvalidOperation.CannotAttackThatFast);

        SetAttackTarget(enemy);

        if (MapTool.SightClearChecker?.Invoke(Location, enemy.Location, true) == false)
            return Result.Fail(InvalidOperation.CreatureIsNotReachable);

        var attackResult = OnAttack(enemy, out var combat);
        if (attackResult.Failed) return attackResult;

        // Pokemon battle system: Only fire OnAttackEnemy event if not a player with Pokemon
        var shouldFireEvent = true;
        if (this is IPlayer player && player.Summons.Any())
        {
            shouldFireEvent = false; // Players with Pokemon should not fire attack events
        }

        if (shouldFireEvent)
        {
            OnAttackEnemy?.Invoke(this, enemy, combat);
        }

        Cooldowns.Start(CooldownType.WeaponAttack, (uint)AttackSpeed);

        return Result.Success;
    }

    public override void Appear(Location location, ICylinderSpectator[] spectators)
    {
        base.Appear(location, spectators);
        foreach (var cylinderSpectator in spectators)
        {
            var spectator = cylinderSpectator.Spectator;

            if (spectator is IPlayer player && player.Group.FlagIsEnabled(PlayerFlag.IgnoredByMonsters)) continue;
            if (spectator is not ICombatActor spectatorEnemy) continue;
            if (spectator.GetType() == GetType()) continue;

            spectatorEnemy.OnEnemyAppears(this);

            if (!spectatorEnemy.IsHostileTo(this)) continue;
            if (!spectatorEnemy.Location.SameFloorAs(Location)) continue;


            SetAsEnemy(spectatorEnemy);
        }
    }

    public override void Disappear(Location location, ICylinderSpectator[] spectators)
    {
        base.Disappear(location, spectators);
    }

    public abstract bool IsHostileTo(ICombatActor enemy);

    public void OnEnemyAppears(ICombatActor enemy)
    {
        if (!enemy.IsHostileTo(this)) return;
        SetAsEnemy(enemy);
    }

    public virtual Result SetAttackTarget(ICreature target)
    {
        if (target is not ICombatActor enemy) return Result.NotPossible;
        if (target?.CreatureId == AutoAttackTargetId) return Result.NotPossible;

        var canAttackResult = AttackValidation.CanAttack(this, enemy);

        if (canAttackResult.Failed)
        {
            InvokeAttackCanceled();
            return canAttackResult;
        }

        var oldAttackTarget = AutoAttackTargetId;
        CurrentTarget = target;

        if (target?.CreatureId == 0)
        {
            StopAttack();
            StopFollowing();
        }

        OnTargetChanged?.Invoke(this, oldAttackTarget, (uint)target?.CreatureId);
        return Result.Success;
    }

    public void Heal(ushort increasing, ICreature healedBy)
    {
        if (increasing <= 0) return;

        if (HealthPoints == MaxHealthPoints) return;

        var oldHealthPoints = HealthPoints;

        HealthPoints = HealthPoints + increasing >= MaxHealthPoints ? MaxHealthPoints : HealthPoints + increasing;

        OnHeal?.Invoke(this, healedBy, increasing);
        EventAggregator.Publish(new CreatureHealthChangedEvent(this, oldHealthPoints, HealthPoints));
    }

    public virtual void TurnInvisible()
    {
        IsInvisible = true;
        OnChangedVisibility?.Invoke(this);
    }

    public override Direction GetNextStep()
    {
        if (IsDead) return Domain.Common.Location.Direction.None;
        return base.GetNextStep();
    }

    public virtual void TurnVisible()
    {
        IsInvisible = false;
        OnChangedVisibility?.Invoke(this);
    }

    public void StartCooldown(Guid cooldownId, uint duration)
    {
        Cooldowns.Start(cooldownId, duration);
    }

    public void StartCooldown(IHasCooldown cooldown)
    {
        Cooldowns.Start(cooldown);
    }

    public bool CooldownHasExpired(IHasCooldown cooldown)
    {
        return Cooldowns.Expired(cooldown);
    }

    public bool CooldownHasExpired(CooldownType type)
    {
        return Cooldowns.Expired(type);
    }

    public virtual DamageResult TakeDamage(IThing enemy, CombatDamageList damages)
    {
        if (enemy?.Equals(this) ?? false) return new DamageResult(damages, false);
        if (!CanBeAttacked) return new DamageResult(damages, false);
        if (IsDead) return new DamageResult(damages, false);

        if (enemy is ICreature c) SetAsEnemy(c);

        var wasDamaged = false;

        foreach (var damage in damages)
        {
            if (damage.Type is DamageType.None) continue;

            ReduceDamage(damage);

            if (damage.Damage <= 0) continue;

            if (damage.Damage > HealthPoints) damage.SetNewDamage((ushort)HealthPoints);

            wasDamaged = true;
        }

        OnDamage(enemy, this, damages);

        return new DamageResult(damages, wasDamaged);
    }

    public void PropagateAttack(AffectedLocation[] area, CombatDamage damage)
    {
        if (IsDead) return;
        if (damage.Damage <= 0) return;

        OnPropagateAttack?.Invoke(this, damage, area);
    }

    public void PropagateAttack(AffectedLocation area, CombatDamage damage)
    {
        PropagateAttack(new[] { area }, damage);
    }

    public abstract void SetAsEnemy(ICreature actor);

    public abstract Result OnAttack(ICombatActor enemy, out CombatAttackResult[] combatAttacks);

    public Result Attack(ICombatActor enemy, ICombatAttack attack, CombatAttackValue value)
    {
        if (enemy?.IsInvisible ?? false) return Result.Fail(InvalidOperation.AttackTargetIsInvisible);

        if (Guard.AnyNull(attack)) return Result.Fail(InvalidOperation.Impossible);

        if (enemy is not null && !CanAttackEnemy(enemy)) return Result.Fail(InvalidOperation.Impossible);

        if (enemy is not null && MapTool.SightClearChecker?.Invoke(Location, enemy.Location, true) == false)
            return Result.Fail(InvalidOperation.CreatureIsNotReachable);

        var result = attack.TryAttack(this, enemy, value, out var combatAttackType);
        if (result is false) return Result.Fail(InvalidOperation.Impossible);

        // Pokemon battle system: Only fire OnAttackEnemy event if not a player with Pokemon
        var shouldFireEvent = true;
        if (this is IPlayer player && player.Summons.Any())
        {
            shouldFireEvent = false; // Players with Pokemon should not fire attack events
        }

        if (shouldFireEvent)
        {
            OnAttackEnemy?.Invoke(this, enemy, new[] { combatAttackType });
        }
        
        return Result.Success;
    }

    public void DisableShieldDefense()
    {
        IsShieldDefenseEnabled = false;
    }

    public void EnableShieldDefense()
    {
        IsShieldDefenseEnabled = true;
    }

    public void IncreaseDamageReceived(byte percentage)
    {
        DamageReceivedPercentage += percentage;
    }

    public void DecreaseDamageReceived(byte percentage)
    {
        DamageReceivedPercentage -= percentage;
    }

    public void RaiseDroppedLootEvent(ICombatActor actor, Loot loot)
    {
        OnDroppedLoot?.Invoke(actor, loot);
    }

    public virtual void Kill(ICombatActor enemy, bool lastHit = false, bool unjustified = false)
    {
        EventAggregator.Publish(new CreatureKillEvent(this, enemy, lastHit, unjustified));
    }

    public virtual void PreAttack(CombatContext combatContext)
    {
        Cooldowns.Start(combatContext.CombatParameters.CooldownType, combatContext.CombatParameters.CooldownDuration);
    }

    public virtual CalculatedAttackDamage CalculateAttackDamage()
    {
        return new CalculatedAttackDamage();
    }

    public abstract bool HasImmunity(Immunity immunity);

    public virtual bool CanBlock(DamageType damage)
    {
        if (damage != DamageType.Melee) return false;
        if (!IsShieldDefenseEnabled) return false;
        var hasCoolDownExpired = Cooldowns.Expired(CooldownType.Block);

        if (!hasCoolDownExpired && _blockCount >= BLOCK_LIMIT) return false;
        return true;
    }

    private void Block()
    {
        if (Cooldowns.Expired(CooldownType.Block))
        {
            Cooldowns.Start(CooldownType.Block, 2000);
            _blockCount = 0;
        }

        _blockCount++;
    }

    public bool Attack(ITile tile, IUsableAttackOnTile item)
    {
        if (tile.ProtectionZone || Tile.ProtectionZone)
        {
            OperationFailService.Send(CreatureId, TextConstants.NOT_PERMITTED_IN_PROTECTION_ZONE);
            return false;
        }

        if (!CanSee(tile.Location)) return false;

        if (MapTool.SightClearChecker?.Invoke(Location, tile.Location, true) == false)
        {
            OperationFailService.Send(CreatureId, TextConstants.YOU_CANNOT_THROW_THERE);
            return false;
        }

        if (!item.Use(this, tile, out var combat)) return false;

        var creature = tile is IDynamicTile t ? tile.TopCreatureOnStack : null;
        
        // Pokemon battle system: Only fire OnAttackEnemy event if not a player with Pokemon
        var shouldFireEvent = true;
        if (this is IPlayer player && player.Summons.Any())
        {
            shouldFireEvent = false; // Players with Pokemon should not fire attack events
        }

        if (shouldFireEvent)
        {
            OnAttackEnemy?.Invoke(this, creature, new[] { combat });
        }

        return true;
    }

    private bool CanAttackEnemy(ICombatActor enemy)
    {
        if (Guard.IsNull(enemy)) return false;
        if (enemy.IsDead || IsDead || !CanSee(enemy.Location) || enemy.Equals(this) || enemy.Tile.ProtectionZone ||
            Tile.ProtectionZone)
            return false;

        return true;
    }

    protected void ReduceHealth(CombatDamage damage)
    {
        ReduceHealth(damage.Damage);
    }

    protected void ReduceHealth(ushort damage)
    {
        HealthPoints = damage > HealthPoints ? 0 : HealthPoints - damage;
    }

    public virtual void Death(IThing by)
    {
        if (by is ICombatActor combatActor)
            //todo: implements real damage
            OnBeforeDeath?.Invoke(this, combatActor, 0);

        Dismiss();

        OnDeath?.Invoke(this, by);
        EventAggregator.Publish(new CreatureDeathEvent(this, by));
    }

    public virtual void Dismiss()
    {
        StopAttack();
        StopFollowing();
        StopWalking();
        Conditions.Clear();
        ReceivedDamages.Clear();
    }

    public abstract void OnDamage(IThing enemy, CombatDamageList damages);

    private void OnDamage(IThing enemy, ICombatActor actor, CombatDamageList damages)
    {
        OnDamage(enemy, damages);

        ReceivedDamages.AddOrUpdateDamage(enemy, damages.TotalDamage, damages.Unjustified);

        // Pokemon battle system: Don't fire event for zero damage attacks (players with Pokemon)
        if (damages.TotalDamage > 0)
        {
            EventAggregator.Publish(new CreatureInjuredEvent(enemy, this, damages));
        }

        if (IsDead) Death(enemy);
    }

    public abstract CombatDamage OnImmunityDefense(CombatDamage damage);

    protected void InvokeAttackCanceled()
    {
        OnAttackCanceled?.Invoke(this);
    }

    #region Events

    public event Heal OnHeal;
    public event StopAttack OnStoppedAttack;
    public event StopAttack OnAttackCanceled;
    public event BlockAttack OnBlockedAttack;
    public event Attack OnAttackEnemy;
    public event BeforeDeath OnBeforeDeath;
    public event Death OnDeath;
    public event AttackTargetChange OnTargetChanged;
    public event ChangeVisibility OnChangedVisibility;
    public event PropagateAttack OnPropagateAttack;
    public event GainExperience OnGainedExperience;
    public event LoseExperience OnLoseExperience;
    public event DropLoot OnDroppedLoot;

    #endregion

    #region Properties

    public bool IsDead => HealthPoints <= 0;
    public virtual decimal AttackSpeed => 2000M;
    public decimal BaseDefenseSpeed { get; }
    public abstract ushort ArmorRating { get; }
    public uint AutoAttackTargetId => CurrentTarget?.CreatureId ?? default;
    public ICreature CurrentTarget { get; private set; }
    public bool Attacking => AutoAttackTargetId > 0;
    public abstract ushort MinimumAttackPower { get; }
    public abstract bool UsingDistanceWeapon { get; }
    public uint AttackEvent { get; set; }
    public virtual bool CanBeAttacked => true; //todo: set as a flag

    public IDictionary<ConditionType, ICondition> Conditions { get; set; } =
        new Dictionary<ConditionType, ICondition>();

    public abstract ushort MaximumAttackPower { get; }
    public abstract ushort MaximumElementalAttackPower { get; }

    #endregion

        /// <summary>
        /// Handles summon teleportation when they're too far from master (Pokedashpota-style)
        /// Teleports summons that are more than 12 tiles away or on different floors
        /// </summary>
        private void HandleSummonTeleportation(Location newLocation)
        {
            if (Summons?.Any() == true)
            {
                // For now, just log when summons should be teleported
                // TODO: Implement actual teleportation when we have access to IMap
                foreach (var summon in Summons.ToList())
                {
                    if (summon is IWalkableCreature walkableSummon)
                    {
                        var distance = newLocation.GetMaxSqmDistance(walkableSummon.Location);
                        var floorDifference = Math.Abs(newLocation.Z - walkableSummon.Location.Z);
                        
                        // Check if summon should be teleported
                        if (distance > 12 || floorDifference > 0)
                        {
                            // TODO: Implement teleportation logic when IMap is available
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// Finds a suitable location near the master for summon teleportation
        /// Checks positions around the master in a spiral pattern
        /// TODO: Implement when IMap access is available
        /// </summary>
        private Location FindSuitableLocationNearMaster(Location masterLocation)
        {
            // For now, return master location as fallback
            // TODO: Implement proper location finding when IMap is available
            return masterLocation;
        }
        
        /// <summary>
        /// Checks if a location is valid for summon teleportation
        /// TODO: Implement when IMap access is available
        /// </summary>
        private bool IsValidTeleportLocation(Location testLocation)
        {
            // For now, assume all locations are valid
            // TODO: Implement proper validation when IMap is available
            return true;
        }
}