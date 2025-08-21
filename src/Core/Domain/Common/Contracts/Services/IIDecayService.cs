using Domain.Common.Contracts.Items;

namespace Domain.Common.Contracts.Services;

public interface IDecayService
{
    void Decay(IItem item);
}