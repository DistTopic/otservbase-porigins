using Domain.Common.Contracts.Creatures;
using Domain.Common.Location.Structs;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Interfaces;

namespace PoriginsServer.Scripts.LuaJIT.Events.Callbacks.Monster;

public class MonsterOnSpawnEventHandler(IEventsCallbacks eventsCallbacks)
{
    public void Execute(IMonster monster, Location position, bool startup, bool artificial)
    {
        eventsCallbacks.ExecuteCallback(EventCallbackType.MonsterOnSpawn, eventCallback =>
        {
            eventCallback.MonsterOnSpawn(monster, position, startup, artificial);
        });
    }
}
