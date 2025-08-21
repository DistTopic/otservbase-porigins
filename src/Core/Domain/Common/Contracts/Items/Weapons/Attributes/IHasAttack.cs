using Domain.Common.Combat;

namespace Domain.Common.Contracts.Items.Weapons.Attributes;

public interface IHasAttack
{
    WeaponAttack WeaponAttack { get; }
}