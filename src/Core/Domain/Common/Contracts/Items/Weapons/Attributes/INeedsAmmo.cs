using Domain.Items.Items.Weapons;

namespace Domain.Common.Contracts.Items.Weapons.Attributes;

public interface INeedsAmmo
{
    bool CanShootAmmunition(Ammo ammo);
}