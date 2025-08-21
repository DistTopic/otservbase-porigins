using Domain.Common.Combat.Structs;

namespace Domain.Combat;

public readonly ref struct DamageResult(CombatDamageList damageList, bool wasDamaged)
{
    public CombatDamageList DamageList { get; } = damageList;
    public bool WasDamaged { get; } = wasDamaged;
}