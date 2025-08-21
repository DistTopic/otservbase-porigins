using Domain.Common.Contracts;
using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Items;
using Domain.Common.Location.Structs;
using Domain.Items.Factories.AttributeFactory;
using Domain.Items.Items;

namespace Domain.Items.Factories;

public class DefenseEquipmentFactory : IFactory
{
    private readonly ChargeableFactory _chargeableFactory;
    private readonly IItemTypeStore _itemTypeStore;

    public DefenseEquipmentFactory(IItemTypeStore itemTypeStore, ChargeableFactory chargeableFactory)
    {
        _itemTypeStore = itemTypeStore;
        _chargeableFactory = chargeableFactory;
    }

    public event CreateItem OnItemCreated;

    public BodyDefenseEquipment Create(IItemType itemType, Location location)
    {
        var chargeable = _chargeableFactory.Create(itemType);

        if (!BodyDefenseEquipment.IsApplicable(itemType)) return null;

        return new BodyDefenseEquipment(itemType, location)
        {
            Chargeable = chargeable,
            ItemTypeFinder = _itemTypeStore.Get
        };
    }
}