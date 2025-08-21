using Domain.Common.Combat;

namespace Domain.Common.Contracts.Items;

public interface IHasElementalDamage
{
    ElementalDamage ElementalDamage { get; }
}