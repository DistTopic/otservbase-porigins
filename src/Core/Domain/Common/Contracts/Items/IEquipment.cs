using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items.Types;

namespace Domain.Common.Contracts.Items;

public interface IEquipment : IDecay, ISkillBonus, IDressable, IProtection, ITransformableEquipment, IChargeable,
    IHasDecay,
    IEquipmentRequirement
{
    IPlayer PlayerDressing { get; }
    event Action<IEquipment> OnDressed;
    event Action<IEquipment> OnUndressed;
}