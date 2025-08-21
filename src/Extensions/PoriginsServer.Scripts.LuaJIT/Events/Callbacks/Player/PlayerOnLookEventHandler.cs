using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Interfaces;

namespace PoriginsServer.Scripts.LuaJIT.Events.Callbacks.Player;

public class PlayerOnLookEventHandler(IEventsCallbacks eventsCallbacks)
{
    public void Execute(IPlayer player, IThing thing, bool isClose)
    {
        eventsCallbacks.ExecuteCallback(EventCallbackType.PlayerOnLook, eventCallback =>
        {
            eventCallback.PlayerOnLook(player, thing, thing.Location, isClose ? 1 : 0);
        });
    }
}
