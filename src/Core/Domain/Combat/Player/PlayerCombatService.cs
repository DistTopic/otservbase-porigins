using Domain.Combat.Attacks;
using Domain.Common.Combat.Structs;
using Domain.Common.Contracts.Creatures;

namespace Domain.Combat.Player;

public class PlayerCombatService(IAttackService attackService)
{
    public void Attack(IPlayer player, ICombatActor target)
    {
        var combatParameter = PlayerCombatParameterBuilder.Build(player, target);

        var combatResult = attackService.Execute(new AttackInput(player, target, combatParameter));

        if (combatResult.Result.Failed) return;

        player.PostAttack(combatParameter, combatResult);
    }
}