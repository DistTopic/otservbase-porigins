using Domain.Common.Contracts.Creatures;
using Domain.Common.Location.Structs;
using PoriginsServer.Scripts.LuaJIT.Events.Callbacks.Monster;

namespace PoriginsServer.Scripts.LuaJIT.Services;

public class MonsterEventService : ICreatureEventSubscriber
{
    private readonly MonsterOnSpawnEventHandler _monsterOnSpawnEventHandler;

    public MonsterEventService(MonsterOnSpawnEventHandler monsterOnSpawnEventHandler)
    {
        _monsterOnSpawnEventHandler = monsterOnSpawnEventHandler;
    }

    public void Subscribe(ICreature creature)
    {
        if (creature is IMonster monster)
        {
            monster.OnSpawned += OnMonsterSpawned;
        }
    }

    public void Unsubscribe(ICreature creature)
    {
        if (creature is IMonster monster)
        {
            monster.OnSpawned -= OnMonsterSpawned;
        }
    }

    private void OnMonsterSpawned(IMonster monster, Location location, bool startup, bool artificial)
    {
        _monsterOnSpawnEventHandler?.Execute(monster, location, startup, artificial);
    }
}
