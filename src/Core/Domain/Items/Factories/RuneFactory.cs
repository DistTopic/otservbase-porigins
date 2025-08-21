using Domain.Common.Contracts;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types;
using Domain.Common.Item;
using Domain.Common.Location.Structs;
using Domain.Items.Items.UsableItems.Runes;
using Domain.Items.Items.UsableItems;

namespace Domain.Items.Factories;

public class RuneFactory : IFactory
{
    public event CreateItem OnItemCreated;

    public IItem Create(IItemType itemType, Location location,
        IDictionary<ItemTypeAttribute, IConvertible> attributes)
    {
        if (!ICumulative.IsApplicable(itemType)) return null;
        if (!Rune.IsApplicable(itemType)) return null;

        if (FieldRune.IsApplicable(itemType)) return new FieldRune(itemType, location, attributes);

        return new Rune(itemType, location, attributes);
    }
}