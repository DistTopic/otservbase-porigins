using Domain.Common;
using Domain.Creatures.Events.Player;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Interfaces;

namespace PoriginsServer.Scripts.LuaJIT.Events.Callbacks.Player;

public class PlayerRotateItemEventEventHandler(IEventsCallbacks eventsCallbacks)
    : IApplicationEventHandler<PlayerRotateItemEvent>
{
    public void Handle(PlayerRotateItemEvent @event)
    {
        eventsCallbacks.ExecuteCallback(
            EventCallbackType.PlayerOnRotateItem,
            callback =>
                callback.PlayerOnRotateItem(@event.Player, @event.Item, @event.Position));
    }
}