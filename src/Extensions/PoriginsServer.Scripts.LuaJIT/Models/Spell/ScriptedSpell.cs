using Domain.Common.Creatures;
using Domain.Creatures.Conditions.Enums;
using Domain.Spells.Entities;

namespace PoriginsServer.Scripts.LuaJIT.Models.Spell;

public abstract class ScriptedSpell : Spell<ScriptedSpell>
{
    public override uint Duration { get; }
    public override ConditionType ConditionType { get; }
    public override EffectT Effect { get; }
}