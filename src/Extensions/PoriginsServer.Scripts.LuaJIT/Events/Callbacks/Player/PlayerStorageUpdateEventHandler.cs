using Domain.Common;
using Domain.Creatures.Events.Player;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Interfaces;

namespace PoriginsServer.Scripts.LuaJIT.Events.Callbacks.Player;

public class PlayerStorageUpdateEventHandler(IEventsCallbacks eventsCallbacks)
    : IApplicationEventHandler<PlayerStorageUpdateEvent>
{
    public void Handle(PlayerStorageUpdateEvent @event)
    {
        eventsCallbacks.ExecuteCallback(
            EventCallbackType.PlayerOnStorageUpdate,
            callback =>
                callback.PlayerOnStorageUpdate(@event.Player, @event.Key, @event.Value, @event.OldValue,
                    @event.CurrentTime));
    }
}