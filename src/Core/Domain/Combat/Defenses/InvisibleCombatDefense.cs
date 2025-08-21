using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Spells;
using Domain.Common.Creatures;
using Domain.Spells.Entities;
using Domain.Spells;

namespace Domain.Combat.Defenses;

public class InvisibleCombatDefense : BaseCombatDefense
{
    public InvisibleCombatDefense(uint duration, EffectT effect)
    {
        Spell = new InvisibleSpell(duration, effect);
    }

    public ISpell Spell { get; }

    public override void Defend(ICombatActor actor)
    {
        Spell?.Invoke(actor, null, false);
    }
}