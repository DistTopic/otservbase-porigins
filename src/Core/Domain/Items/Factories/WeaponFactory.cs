using Domain.Common.Contracts;
using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types;
using Domain.Common.Item;
using Domain.Common.Location.Structs;
using Domain.Items.Factories.AttributeFactory;
using Domain.Items.Items.Weapons;

namespace Domain.Items.Factories;

public class WeaponFactory : IFactory
{
    private readonly ChargeableFactory _chargeableFactory;
    private readonly IItemTypeStore _itemTypeStore;

    public WeaponFactory(ChargeableFactory chargeableFactory, IItemTypeStore itemTypeStore)
    {
        _chargeableFactory = chargeableFactory;
        _itemTypeStore = itemTypeStore;
    }

    public event CreateItem OnItemCreated;

    public IItem Create(
        IItemType itemType,
        Location location,
        IDictionary<ItemTypeAttribute, IConvertible> itemTypeAttributes,
        IDictionary<ItemAttribute, IConvertible> itemAttributes)
    {
        var chargeable = _chargeableFactory.Create(itemType);

        if (MeleeWeapon.IsApplicable(itemType))
            return new MeleeWeapon(itemType, location, itemAttributes)
            {
                Chargeable = chargeable,
                ItemTypeFinder = _itemTypeStore.Get
            };
        if (DistanceWeapon.IsApplicable(itemType))
            return new DistanceWeapon(itemType, location)
            {
                ItemTypeFinder = _itemTypeStore.Get,
                Chargeable = chargeable
            };
        if (MagicWeapon.IsApplicable(itemType))
            return new MagicWeapon(itemType, location)
            {
                ItemTypeFinder = _itemTypeStore.Get,
                Chargeable = chargeable
            };

        if (ICumulative.IsApplicable(itemType))
        {
            if (ThrowableWeapon.IsApplicable(itemType))
                return new ThrowableWeapon(itemType, location, itemTypeAttributes, itemAttributes);
            if (Ammo.IsApplicable(itemType)) return new Ammo(itemType, location, itemTypeAttributes, itemAttributes);
        }

        return null;
    }
}