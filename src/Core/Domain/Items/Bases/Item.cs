using Domain.Common.Contracts.Items;
using Domain.Common.Location.Structs;

namespace Domain.Items.Bases;

public class Item : BaseItem
{
    public Item(IItemType metadata, Location location) : base(metadata, location)
    {
    }
}