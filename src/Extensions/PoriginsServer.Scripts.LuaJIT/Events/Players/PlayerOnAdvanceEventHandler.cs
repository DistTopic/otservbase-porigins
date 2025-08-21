using Domain.Common.Contracts;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Creatures;
using PoriginsServer.Scripts.LuaJIT.Interfaces;

namespace PoriginsServer.Scripts.LuaJIT.Events.Players;

public class PlayerOnAdvanceEventHandler : IGameEventHandler
{
    private readonly ICreatureEvents _creatureEvents;

    public PlayerOnAdvanceEventHandler(ICreatureEvents creatureEvents)
    {
        _creatureEvents = creatureEvents;
    }

    public void Execute(IPlayer player, SkillType skill, int oldValue, int newValue)
    {
        _creatureEvents.PlayerAdvance(player, skill, oldValue, newValue);
    }
}