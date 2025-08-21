using Domain.Common.Contracts;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types;

namespace Domain.Items.Factories.AttributeFactory;

public class SkillBonusFactory : IFactory
{
    public event CreateItem OnItemCreated;

    public ISkillBonus Create(IItemType itemType)
    {
        //if (itemType.Attributes.SkillBonuses is not { } skillBonuses) return null;
        //if (!skillBonuses.Any()) return null;

        //return new SkillBonus();
        return null;
    }
}