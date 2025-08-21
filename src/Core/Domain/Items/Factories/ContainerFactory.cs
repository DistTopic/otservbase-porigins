using Domain.Common.Contracts;
using Domain.Common.Contracts.Items;
using Domain.Common.Location.Structs;
using Domain.Items.Items.Containers.Container;

namespace Domain.Items.Factories;

public class ContainerFactory : IFactory
{
    public event CreateItem OnItemCreated;


    public IItem Create(IItemType itemType, Location location, IEnumerable<IItem> children)
    {
        if (Depot.Depot.IsApplicable(itemType)) return new Depot.Depot(itemType, location, children);
        if (Container.IsApplicable(itemType)) return new Container(itemType, location, children);

        return null;
    }
}