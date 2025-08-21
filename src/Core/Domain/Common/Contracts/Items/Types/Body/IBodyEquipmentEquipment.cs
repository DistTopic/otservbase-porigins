using System.Collections.Immutable;
using System.Text;
using Domain.Common.Creatures;
using Domain.Common.Item;
using Domain.Creatures.Player.Inventory;

namespace Domain.Common.Contracts.Items.Types.Body;

public interface IInventoryEquipment : IEquipmentRequirement, IMovableThing
{
    public Slot Slot => Metadata.BodyPosition;
}

public interface IBodyEquipmentEquipment : IDressable, IInventoryEquipment
{
    bool Pickupable => true;

    ushort MinimumLevelRequired => Metadata.Attributes.GetAttribute<ushort>(ItemTypeAttribute.MinimumLevel);

    public ImmutableDictionary<SkillType, sbyte> SkillBonus =>
        Metadata.Attributes.SkillBonuses.ToImmutableDictionary();

    public WeaponType WeaponType => Metadata.WeaponType;

    protected string RequirementText
    {
        get
        {
            var stringBuilder = new StringBuilder();
            var sufix = "\nIt can only be wielded properly by";
            //todo: add vocations 
            if (MinLevel > 0) stringBuilder.Append($" of level {MinLevel} or higher");

            return $"{sufix} {stringBuilder}";
        }
    }
}