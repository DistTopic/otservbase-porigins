using Domain.Common;
using Domain.Creatures.Events.Player;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Interfaces;

namespace PoriginsServer.Scripts.LuaJIT.Events.Callbacks.Player;

public class PlayerThinkUpdateEventHandler(IEventsCallbacks eventsCallbacks)
    : IApplicationEventHandler<PlayerThinkEvent>
{
    public void Handle(PlayerThinkEvent @event)
    {
        eventsCallbacks.ExecuteCallback(
            EventCallbackType.PlayerOnThink,
            callback =>
                callback.PlayerOnThink(@event.Player, @event.Interval));
    }
}