using Domain.Common.Contracts.World;

namespace Domain.Common.Contracts.Creatures;

public interface INpcFactory
{
    INpc Create(string name, ISpawnPoint spawn = null);
}