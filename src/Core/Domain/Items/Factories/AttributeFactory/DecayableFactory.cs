using Domain.Common.Contracts.Items;
using Domain.Common.Helpers;
using Domain.Items.Items.Attributes;

namespace Domain.Items.Factories.AttributeFactory;

public class DecayableFactory
{
    public static Decayable CreateIfItemIsDecayable(IItem item)
    {
        if (Guard.AnyNull(item)) return null;

        return item.HasDecayBehavior ? new Decayable(item) : null;
    }
}