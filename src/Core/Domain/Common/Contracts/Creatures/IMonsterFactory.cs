using Domain.Common.Contracts.World;

namespace Domain.Common.Contracts.Creatures;

public interface IMonsterFactory
{
    IMonster Create(string name, ISpawnPoint spawn = null);
    IMonster CreateSummon(string name, ICreature master);
    IMonster CreateSummon(string name, ICreature master, ushort level, ushort boost);
}