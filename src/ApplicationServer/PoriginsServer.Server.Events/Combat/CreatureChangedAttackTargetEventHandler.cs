using Domain.Combat.Monster;
using Domain.Combat.Player;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Results;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Tasks;
using Domain.Creatures.Player;
using Domain.Common.Enums;
using System.Linq;

namespace PoriginsServer.Server.Events.Combat;

public class CreatureChangedAttackTargetEventHandler(
    IGameServer game,
    MonsterCombatService monsterCombatService,
    PlayerCombatService playerCombatService)
{
    public void Execute(ICombatActor actor, uint oldTarget, uint newTarget)
    {
        if (actor.AttackEvent != 0) return;

        // Pokemon battle system: NEVER schedule attack events for players WITHOUT Pokemon
        // Only players WITH Pokemon can attack (the Pokemon does the actual attacking)
        if (actor is IPlayer actorPlayer && !actorPlayer.Summons.Any())
            return; // Do not schedule any attack events for players without Pokemon

        var result = Attack(actor);
        var attackSpeed = result ? actor.AttackSpeed : 300;
        actor.AttackEvent = game.Scheduler.AddEvent(new SchedulerEvent((int)attackSpeed, () => Attack(actor)));
    }

    private bool Attack(ICombatActor actor)
    {
        var result = Result.NotPossible;

        // Pokemon battle system: NEVER allow players WITHOUT Pokemon to attack directly
        if (actor is IPlayer actorPlayer && !actorPlayer.Summons.Any())
        {
            // Cancel any existing attack event and return
            if (actor.AttackEvent != 0)
            {
                game.Scheduler.CancelEvent(actor.AttackEvent);
                actor.AttackEvent = 0;
            }
            return false; // Never allow player attacks when they don't have Pokemon
        }

        if (actor.Attacking)
        {
            game.CreatureManager.TryGetCreature(actor.AutoAttackTargetId, out var creature);

            result = AttackEnemy(actor, creature);
        }
        else
        {
            if (actor.AttackEvent != 0)
            {
                game.Scheduler.CancelEvent(actor.AttackEvent);
                actor.AttackEvent = 0;
            }
        }

        if (actor.AttackEvent == 0) return result.Succeeded;

        actor.AttackEvent = 0;
        Execute(actor, 0, 0);

        return result.Succeeded;
    }

    private Result AttackEnemy(ICombatActor actor, ICreature victim)
    {
        // Pokemon battle system: NEVER allow players WITHOUT Pokemon to execute attacks
        if (actor is IPlayer actorPlayer && !actorPlayer.Summons.Any())
            return Result.NotPossible;

        // if (actor is IPlayer playerAggressor && victim is IPlayer playerEnemy)
        //     skullService.UpdateSkullOnAttack(playerAggressor, playerEnemy);

        if (victim is not ICombatActor target) return Result.NotPossible;

        switch (actor)
        {
            case IMonster monster:
                monsterCombatService.Attack(monster, target);
                break;
            case IPlayer playerAttacker:
                playerCombatService.Attack(playerAttacker, target);
                break;
        }

        return Result.Success;
    }
}