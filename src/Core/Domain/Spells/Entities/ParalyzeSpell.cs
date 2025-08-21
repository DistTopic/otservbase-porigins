using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Creatures;
using Domain.Common.Results;
using Domain.Creatures.Conditions.Enums;

namespace Domain.Spells.Entities;

public class ParalyzeSpell : Spell<ParalyzeSpell>
{
    private float MaxA;
    private float MaxB;

    private float MinA;
    private float MinB;
    public override string Name => "Paralyze";
    public override EffectT Effect => EffectT.GlitterRed;
    public virtual ushort SpeedChange => 200;
    public override uint Duration => 10000;
    public override ushort ManaConsumption => 60;
    public override ConditionType ConditionType => ConditionType.Paralyze;

    public override Result OnCast(ICombatActor caster, IThing target, bool isHotkey)
    {
        var min = caster.Speed * MinA + MinB;
        var max = caster.Speed * MaxA + MaxB;

        caster.DecreaseSpeed(SpeedChange);
        return Result.Success;
    }

    public override void OnEnd(ICombatActor actor)
    {
        actor.IncreaseSpeed(SpeedChange);
        base.OnEnd(actor);
    }

    public void SetFormula(float minA, float minB, float maxA, float maxB)
    {
        MinA = minA;
        MinB = minB;
        MaxA = maxA;
        MaxB = maxB;
    }
}