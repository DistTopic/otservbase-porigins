using Domain.Common.Combat.Structs;

namespace Domain.Common.Contracts.Items.Types;

public interface IProtection
{
    bool Protect(CombatDamage damage);
}