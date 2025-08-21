using Domain.Common.Contracts.Items;
using Domain.Common.Item;
using Domain.Common.Location.Structs;
using Domain.Items.Bases;
using Domain.Common.Helpers;

namespace Domain.Items.Items;

public class Sign : BaseItem
{
    public Sign(IItemType metadata, Location location) : base(metadata, location)
    {
    }

    public string Text => Attributes.GetAttribute(ItemAttribute.Text);

    public override string GetLookText(bool isClose = false,
        bool showInternalDetails = false)
    {
        var lookText = base.GetLookText(isClose, showInternalDetails);

        return string.IsNullOrWhiteSpace(Text) ? lookText : $"{lookText}\nYou read: {Text.AddEndOfSentencePeriod()}";
    }

    public static bool IsApplicable(IItemType type, IDictionary<ItemAttribute, IConvertible> attributes)
    {
        return type.Group == ItemGroup.Sign ||
               (attributes != null && attributes.ContainsKey(ItemAttribute.Text) &&
                !type.Flags.Contains(ItemFlag.Usable)) ||
               (type.Attributes.GetAttribute(ItemTypeAttribute.Type)
                   ?.Equals("sign", StringComparison.InvariantCultureIgnoreCase) ?? false);
    }
}