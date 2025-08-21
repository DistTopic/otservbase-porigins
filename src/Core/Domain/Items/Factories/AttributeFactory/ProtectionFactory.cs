using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types;
using Domain.Items.Items.Attributes;

namespace Domain.Items.Factories.AttributeFactory;

public class ProtectionFactory
{
    public static IProtection Create(IItem item)
    {
        if (item.Metadata.Attributes.DamageProtection is not { } damageProtection) return null;
        if (damageProtection.Count == 0) return null;

        return new Protection(item);
    }
}