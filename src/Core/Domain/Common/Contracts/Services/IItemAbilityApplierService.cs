using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Results;

namespace Domain.Common.Contracts.Services;

public interface IItemAbilityApplierService
{
    Result ApplyAbilities(IPlayer player, IItem item);
    Result RemoveAbilities(IPlayer player, IItem item);
}