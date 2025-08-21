using Domain.Common.Contracts.World;

namespace Domain.Common.Contracts.Creatures;

public delegate void CreatureCreated(ICreature creature);

public interface ICreatureFactory
{
    IMonster CreateMonster(string name, ISpawnPoint spawn = null);
    INpc CreateNpc(string name, ISpawnPoint spawn = null);
    IPlayer CreatePlayer(IPlayer playerModel);
    IMonster CreateSummon(string name, ICreature master);
    IMonster CreateSummon(string name, ICreature master, ushort level, ushort boost);
    event CreatureCreated OnCreatureCreated;
}