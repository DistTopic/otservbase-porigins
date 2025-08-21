using Domain.Common.Contracts.Spells;
using Domain.Common.Creatures;
using Domain.Creatures.Conditions.Enums;

namespace Domain.Spells.Entities;

public abstract class CommandSpell : Spell<CommandSpell>, ICommandSpell
{
    public CommandSpell()
    {
    }

    protected CommandSpell(ConditionType conditionType)
    {
        ConditionType = conditionType;
    }

    public override ConditionType ConditionType { get; }
    public override uint Duration => 0;
    public override bool ShouldSay => false;
    public object[] Params { get; set; }
    public override EffectT Effect => EffectT.GlitterRed;
}