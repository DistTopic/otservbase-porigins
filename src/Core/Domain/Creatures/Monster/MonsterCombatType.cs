using Domain.Common.Combat.Structs;
using Domain.Common.Contracts.Spells;

namespace Domain.Creatures.Monster;

public class MonsterCombatType
{
    public Guid Id { get; } = Guid.NewGuid();
    public byte AttackChance { get; set; }
    public uint Interval { get; set; }
    public CombatParameter CombatParameter { get; set; }
    public bool NeedTarget { get; set; } = true;
    public ISpell Spell { get; set; }
}