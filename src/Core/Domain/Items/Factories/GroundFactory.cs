using Domain.Common.Contracts;
using Domain.Common.Contracts.Items;
using Domain.Common.Location.Structs;
using Domain.Items.Items;

namespace Domain.Items.Factories;

public class GroundFactory : IFactory
{
    public event CreateItem OnItemCreated;


    public IItem Create(IItemType itemType, Location location)
    {
        if (Ground.IsApplicable(itemType)) return new Ground(itemType, location);

        return null;
    }
}