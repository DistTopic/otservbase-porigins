using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Creatures;
using Domain.Common.Helpers;
using Domain.Common.Results;
using Domain.Creatures.Conditions.Enums;

namespace Domain.Spells.Entities;

public class HealSpell : Spell<HealSpell>
{
    public HealSpell(MinMax minMax, EffectT effect)
    {
        Effect = effect;
        Min = (ushort)minMax.Min;
        Max = (ushort)minMax.Max;
    }

    public override string Name => "Healing";
    public override EffectT Effect { get; } = EffectT.GlitterBlue;
    public override ushort ManaConsumption => 60;
    public override ConditionType ConditionType => ConditionType.None;
    public virtual ushort Min { get; }
    public virtual ushort Max { get; }
    public override uint Duration => 0;

    public override Result OnCast(ICombatActor caster, IThing target, bool isHotkey)
    {
        var hpToIncrease = GameRandom.Random.NextInRange(Min, Max);
        caster.Heal((ushort)hpToIncrease, caster);
        return Result.Success;
    }
}