using Domain.Common.Contracts.Creatures;

namespace Domain.Common.Contracts.Services;

public interface IExperienceSharingService
{
    void Share(ICreature creature);
}