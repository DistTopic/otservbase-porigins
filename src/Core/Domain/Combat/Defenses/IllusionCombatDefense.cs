using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Spells;
using Domain.Common.Creatures;
using Domain.Spells.Entities;
using Domain.Spells;

namespace Domain.Combat.Defenses;

public class IllusionCombatDefense : BaseCombatDefense
{
    public IllusionCombatDefense(uint duration, string monsterName, EffectT effect,
        IMonsterTypeStore monsterTypeStore) //todo: remove dataManager from here
    {
        Spell = new IllusionSpell(duration, monsterName, monsterTypeStore, effect);
    }

    public ISpell Spell { get; }

    public override void Defend(ICombatActor actor)
    {
        Spell?.Invoke(actor, null, false);
    }
}