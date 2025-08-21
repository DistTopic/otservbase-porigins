using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Spells;
using Domain.Common.Creatures;
using Domain.Spells.Entities;
using Domain.Spells;

namespace Domain.Combat.Defenses;

public class HasteCombatDefense : BaseCombatDefense
{
    public HasteCombatDefense(uint duration, ushort speedBoost, EffectT effect)
    {
        Spell = new HasteSpell(duration, speedBoost, effect);
    }

    public ISpell Spell { get; }

    public override void Defend(ICombatActor actor)
    {
        Spell?.Invoke(actor, null, false);
    }
}