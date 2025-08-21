using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.World;
using Domain.Common.Location.Structs;

namespace Domain.Creatures.Monster.Summon;

public class Summon : Monster, ISummon
{
    public Summon(IMonsterType type, IMapTool mapTool, ICreature master) : base(type, mapTool, null)
    {
        Master = master;
        Master.Summons.Add(this);

        if (master is not ICombatActor actor) return;
        actor.OnDeath += OnMasterKilled;
        actor.OnTargetChanged += OnMasterTargetChange;
        actor.OnStoppedAttack += OnMasterStoppedAttack;

        if (master is not IPlayer player) return;
        player.OnLoggedOut += OnMasterLoggedOut;
    }
    
    // Constructor with level and boost for Pokemon summons
    public Summon(IMonsterType type, IMapTool mapTool, ICreature master, ushort level, ushort boost) : base(type, mapTool, null, level, boost)
    {
        Master = master;
        Master.Summons.Add(this);

        if (master is not ICombatActor actor) return;
        actor.OnDeath += OnMasterKilled;
        actor.OnTargetChanged += OnMasterTargetChange;
        actor.OnStoppedAttack += OnMasterStoppedAttack;

        if (master is not IPlayer player) return;
        player.OnLoggedOut += OnMasterLoggedOut;
    }

    public override bool IsSummon => true;
    
    public ICreature Master { get; }

    public override void SetAsEnemy(ICreature creature)
    {
        if (IsDead) return;
        if (Master.Equals(creature)) return;
        if (creature is Summon summon && summon.Master.Equals(Master)) return;

        base.SetAsEnemy(creature);
    }

    public override void Born(Location location)
    {
        // Call base implementation that handles ResetHealthPoints, SetNewLocation, State setting, and events
        base.Born(location);
        
        // Override the OnSpawned event call to mark summons as artificial
        // Base.Born already called OnSpawned(this, location, false, false)
        // We need to call it again with artificial = true for summons
        TriggerSpawnedEvent(location, false, true);
        
        Awake();
    }

    public override void UpdateState()
    {
        if (Master is not IPlayer player)
        {
            base.UpdateState();
            return;
        }

        if (player.CurrentTarget is not null)
        {
            // Check if targeting self - this shouldn't happen
            if (player.CurrentTarget.CreatureId == CreatureId)
            {
                Follow(Master);
                return;
            }
            
            // Check if targeting another summon of the same master
            if (player.CurrentTarget is ISummon targetSummon && targetSummon.Master?.CreatureId == Master.CreatureId)
            {
                Follow(Master);
                return;
            }
            
            // Check if target is friendly/same team
            if (Master.Summons.Any(s => s.CreatureId == player.CurrentTarget.CreatureId))
            {
                Follow(Master);
                return;
            }
            
            ChangeAttackTarget(player.CurrentTarget);
            return;
        }

        Follow(Master);
    }

    public override void Dismiss()
    {
        Master.Summons.Remove(this);

        if (Master is not ICombatActor actor) return;
        actor.OnDeath -= OnMasterKilled;
        actor.OnTargetChanged -= OnMasterTargetChange;
        actor.OnStoppedAttack -= OnMasterStoppedAttack;

        if (Master is not IPlayer player) return;
        player.OnLoggedOut -= OnMasterLoggedOut;

        base.Dismiss();
    }

    public override bool IsHostileTo(ICombatActor enemy)
    {
        if (Master is IPlayer player)
        {
            if (enemy.Equals(this)) return false;
            if (enemy.Equals(player)) return false;

            // Pokemon should not attack other Pokemon of the same master/team
            if (enemy is ISummon otherSummon && otherSummon.Master?.CreatureId == player.CreatureId)
                return false;
            
            // Pokemon should not attack wild Pokemon unless provoked (like Pokedashpota)
            if (enemy is IMonster monster && !(enemy is ISummon))
                return false;

            return true; // Can attack players and enemy Pokemon
        }

        return base.IsHostileTo(enemy);
    }

    public override void Death(IThing by)
    {
        base.Death(by);

        Master.Summons.Remove(this);

        Dismiss();
    }

    private void Die()
    {
        HealthPoints = 0;
        Death(this);
    }


    private void OnMasterKilled(ICombatActor master, IThing by) => Die();

    private void OnMasterTargetChange(ICombatActor actor, uint oldTargetId, uint newTargetId)
    {
        Targets.Clear();

        SetAsEnemy(actor.CurrentTarget);
        ChangeAttackTarget(actor.CurrentTarget);
    }

    private void OnMasterStoppedAttack(ICombatActor actor) => StopAttack();

    private void OnMasterLoggedOut(IPlayer player) => Die();
}