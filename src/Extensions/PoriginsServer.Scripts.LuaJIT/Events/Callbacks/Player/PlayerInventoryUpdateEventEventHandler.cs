using Domain.Common;
using Domain.Creatures.Events.Player;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Interfaces;

namespace PoriginsServer.Scripts.LuaJIT.Events.Callbacks.Player;

public class PlayerInventoryUpdateEventEventHandler(IEventsCallbacks eventsCallbacks)
    : IApplicationEventHandler<PlayerInventoryUpdateEvent>
{
    public void Handle(PlayerInventoryUpdateEvent @event)
    {
        eventsCallbacks.ExecuteCallback(
            EventCallbackType.PlayerOnInventoryUpdate,
            callback =>
                callback.PlayerOnInventoryUpdate(@event.Player, @event.Item, @event.Slot, @event.Equip));
    }
}