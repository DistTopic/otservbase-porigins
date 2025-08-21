using Domain.Common.Combat.Structs;
using Domain.Common.Contracts.Creatures;

namespace Domain.Common.Contracts.Combat.Attacks;

public interface ICombatAttack
{
    bool TryAttack(ICombatActor actor, ICombatActor enemy, CombatAttackValue option,
        out CombatAttackResult combatResult);
}