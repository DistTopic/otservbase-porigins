using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Spells;
using Domain.Common.Creatures;
using Domain.Spells.Entities;
using Domain.Spells;

namespace Domain.Combat.Defenses;

public class HealCombatDefense : BaseCombatDefense
{
    public HealCombatDefense(int min, int max, EffectT effect) //todo: remove dataManager from here
    {
        Spell = new HealSpell(new MinMax(min, max), effect);
    }

    public ISpell Spell { get; }

    public override void Defend(ICombatActor actor)
    {
        Spell?.Invoke(actor, null, false);
    }
}