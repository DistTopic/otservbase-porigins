using Domain.Common.Contracts.Creatures;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Interfaces;
using PoriginsServer.Server.Common.Contracts.Scripts.Services;
using Serilog;

namespace PoriginsServer.Scripts.LuaJIT.ScriptServices;

public class LuaCreatureEventsScriptService : ICreatureEventsScriptService
{
    #region Constructors

    public LuaCreatureEventsScriptService(
        ILuaStartup luaStartup,
        ILogger logger,
        IActions actions,
        ICreatureEvents creatureEvents,
        IGlobalEvents globalEvents,
        ITalkActions talkActions)
    {
        _logger = logger;

        _creatureEvents = creatureEvents;
    }

    #endregion

    #region Public Methods

    public void ExtendedOpcodeHandle(IPlayer player, byte opcode, string buffer)
    {
        foreach (var creatureEvent in _creatureEvents.GetCreatureEvents(player.CreatureId,
                     CreatureEventType.CREATURE_EVENT_EXTENDED_OPCODE))
            creatureEvent.ExecuteOnExtendedOpcode(player, opcode, buffer);
    }

    #endregion

    #region Dependency Injections

    /// <summary>
    ///     A reference to the <see cref="ILogger" /> instance in use.
    /// </summary>
    private readonly ILogger _logger;

    /// <summary>
    ///     A reference to the <see cref="ICreatureEvents" /> instance in use.
    /// </summary>
    private readonly ICreatureEvents _creatureEvents;

    #endregion
}