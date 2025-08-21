using Domain.Common.Contracts;
using Domain.Common.Contracts.Creatures;
using PoriginsServer.Scripts.LuaJIT.Interfaces;

namespace PoriginsServer.Scripts.LuaJIT.Events.Players;

public class PlayerOnLogoutEventHandler : IGameEventHandler
{
    private readonly ICreatureEvents _creatureEvents;

    public PlayerOnLogoutEventHandler(ICreatureEvents creatureEvents)
    {
        _creatureEvents = creatureEvents;
    }

    public void Execute(IPlayer player)
    {
        _creatureEvents.PlayerLogout(player);
    }
}