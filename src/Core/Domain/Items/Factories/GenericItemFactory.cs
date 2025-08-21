using Domain.Common.Contracts;
using Domain.Common.Contracts.Items;
using Domain.Common.Location.Structs;
using Domain.Items.Bases;

namespace Domain.Items.Factories;

public class GenericItemFactory : IFactory
{
    public event CreateItem OnItemCreated;

    public IItem Create(IItemType itemType, Location location)
    {
        return new Item(itemType, location);
    }
}