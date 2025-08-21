using Domain.Common.Combat.Structs;

namespace Domain.Combat.Attacks;

public interface IAttackService
{
    CombatResult Execute(AttackInput attackInput);
}