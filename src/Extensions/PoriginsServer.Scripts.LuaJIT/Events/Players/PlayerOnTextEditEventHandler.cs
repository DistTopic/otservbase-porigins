using Domain.Common.Contracts;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Interfaces;

namespace PoriginsServer.Scripts.LuaJIT.Events.Players;

public class PlayerOnTextEditEventHandler : IGameEventHandler
{
    private readonly ICreatureEvents _creatureEvents;

    public PlayerOnTextEditEventHandler(ICreatureEvents creatureEvents)
    {
        _creatureEvents = creatureEvents;
    }

    public void Execute(IPlayer player, IItem item, string text)
    {
        foreach (var creatureEvent in _creatureEvents.GetCreatureEvents(player.CreatureId,
                     CreatureEventType.CREATURE_EVENT_TEXTEDIT))
            creatureEvent.ExecuteOnTextEdit(player, item, text);
    }
}