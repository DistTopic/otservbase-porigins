using Domain.Combat.Calculations;
using Domain.Common.Combat.Structs;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types.Body;
using Domain.Common.Contracts.Items.Weapons.Attributes;
using Domain.Common.Creatures;
using Domain.Common.Item;
using Domain.Items.Items.Weapons;
using Domain.Common.Parsers;

namespace Domain.Combat.Player;

public static class PlayerCombatParameterBuilder
{
    public static CombatParameter Build(IPlayer player, IThing target)
    {
        if (player is null) return null;

        var elementalDamage = CalculateElementalAttack(player);

        var damageType = GetDamageType(player);
        damageType = damageType is DamageType.None ? DamageType.Melee : damageType;

        return new CombatParameter
        {
            MinDamage = player.MinimumAttackPower,
            MaxDamage = player.MaximumAttackPower,
            DamageType = damageType,
            Range = player.Inventory.Weapon is IHasRange weapon ? player.Inventory.Weapon.Range : null,
            Effect = EffectT.None,
            Spread = 5,
            ShootType = GetShootType(player),
            ExtraAttack = elementalDamage,
            CooldownType = CooldownType.WeaponAttack,
            CooldownDuration = (uint)player.AttackSpeed,
            IsMagicalAttack = player.Inventory.Weapon is MagicWeapon,
            UsingWeapon = true,
            HitChance = HitChanceCalculation.GetHitChance(player.Inventory.Weapon,
                player.GetSkillLevel(player.SkillInUse),
                (byte)player.Location.GetSqmDistance(target.Location))
        };
    }

    private static DamageType GetDamageType(IPlayer player)
    {
        if (player.Inventory.Weapon is null) return DamageType.Physical;

        if (player.Inventory.Weapon is MagicWeapon) return player.Inventory.Weapon.Metadata.ShootType.ToDamageType();

        if (player.Inventory.Weapon is IDistanceWeapon)
            return player.Inventory.Ammo?.Metadata?.DamageType ?? DamageType.Physical;

        return player.Inventory.Weapon.Metadata.DamageType;
    }

    private static ShootType GetShootType(IPlayer player)
    {
        var weapon = player.Inventory.Weapon;
        var ammo = player.Inventory.Ammo;

        return weapon switch
        {
            INeedsAmmo distanceWeapon when distanceWeapon.CanShootAmmunition(player.Inventory.Ammo) =>
                ammo?.ShootType ?? ShootType.None,
            ThrowableWeapon throwableDistanceWeapon => throwableDistanceWeapon.Metadata.ShootType,
            MagicWeapon magicWeapon => magicWeapon.Metadata.ShootType,
            _ => ShootType.None
        };
    }

    private static ExtraAttack CalculateElementalAttack(ICombatActor aggressor)
    {
        if (aggressor.MaximumElementalAttackPower is 0) return default;

        if (aggressor is not IPlayer player) return default;

        var damageType = player.Inventory.TotalElementalAttack.DamageType;

        if (damageType == DamageType.None) return default;

        return new ExtraAttack
        {
            MinDamage = aggressor.MinimumAttackPower,
            MaxDamage = aggressor.MaximumElementalAttackPower,
            DamageType = damageType
        };
    }
}