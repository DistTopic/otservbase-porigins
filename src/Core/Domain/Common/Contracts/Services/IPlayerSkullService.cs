using Domain.Common.Contracts.Creatures;

namespace Domain.Common.Contracts.Services;

public interface IPlayerSkullService
{
    void UpdatePlayerSkull(IPlayer aggressor);
    void UpdateSkullOnAttack(IPlayer aggressor, IPlayer victim);
}