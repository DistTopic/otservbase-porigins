using Domain.Common;
using Domain.Creatures.Events.Player;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Interfaces;

namespace PoriginsServer.Scripts.LuaJIT.Events.Callbacks.Player;

public class PlayerWalkEventEventHandler(IEventsCallbacks eventsCallbacks)
    : IApplicationEventHandler<PlayerWalkEvent>
{
    public void Handle(PlayerWalkEvent @event)
    {
        eventsCallbacks.ExecuteCallback(
            EventCallbackType.PlayerOnWalk,
            callback =>
                callback.PlayerOnWalk(@event.Player, (byte)@event.Direction));
    }
}