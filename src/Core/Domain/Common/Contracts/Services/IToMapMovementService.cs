using Domain.Common.Contracts.Creatures;
using Domain.Common.Creatures.Structs;

namespace Domain.Common.Contracts.Services;

public interface IToMapMovementService
{
    void Move(IPlayer player, MovementParams itemThrow);
}