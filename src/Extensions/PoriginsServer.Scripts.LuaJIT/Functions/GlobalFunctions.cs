using LuaNET;
using Domain.Chat;
using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.World;
using Domain.Common.Location;
using Domain.Common.Combat.Structs;
using Domain.Common.Item;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Functions.Interfaces;
using PoriginsServer.Scripts.LuaJIT.Interfaces;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Tasks;
using PoriginsServer.Server.Tasks;
using Serilog;

namespace PoriginsServer.Scripts.LuaJIT.Functions;

public class GlobalFunctions : LuaScriptInterface, IGlobalFunctions
{
    private static ILuaEnvironment _luaEnvironment;
    private static ILogger _logger;
    private static IScheduler _scheduler;
    private static IChatChannelStore _chatChannelStore;
    private static IGameServer _gameServer;
    private static IGameCreatureManager _gameCreatureManager;
    private static IMap _map;

    public GlobalFunctions(
        ILuaEnvironment luaEnvironment,
        ILogger logger,
        IScheduler scheduler,
        IChatChannelStore chatChannelStore,
        IGameServer gameServer,
        IGameCreatureManager gameCreatureManager,
        IMap map) : base(nameof(GlobalFunctions))
    {
        _luaEnvironment = luaEnvironment;
        _logger = logger;
        _scheduler = scheduler;
        _chatChannelStore = chatChannelStore;
        _gameServer = gameServer;
        _gameCreatureManager = gameCreatureManager;
        _map = map;
    }

    public void Init(LuaState luaState)
    {
        RegisterGlobalMethod(luaState, "rawgetmetatable", LuaRawGetMetatable);
        RegisterGlobalMethod(luaState, "addEvent", LuaAddEvent);
        RegisterGlobalMethod(luaState, "stopEvent", LuaStopEvent);
        RegisterGlobalMethod(luaState, "sendChannelMessage", LuaSendChannelMessage);
        RegisterGlobalMethod(luaState, "getWorldTime", LuaGetWorldTime);
        RegisterGlobalMethod(luaState, "getWorldLight", LuaGetWorldLight);
        RegisterGlobalMethod(luaState, "createCombatArea", LuaCreateCombatArea);
        
        // Pokemon Combat Functions - Essential for Pokemon moves like PokeDashPota
        RegisterGlobalMethod(luaState, "doAreaCombatHealth", LuaDoAreaCombatHealth);
        RegisterGlobalMethod(luaState, "doTargetCombatHealth", LuaDoTargetCombatHealth);
        RegisterGlobalMethod(luaState, "doSendMagicEffect", LuaDoSendMagicEffect);
    }

    private static int HandleCreateCombatFunction(LuaState L)
    {
        return 1;
    }

    private static int LuaRawGetMetatable(LuaState luaState)
    {
        // rawgetmetatable(metatableName)
        Lua.GetMetaTable(luaState, GetString(luaState, 1));
        return 1;
    }

    private static int LuaAddEvent(LuaState luaState)
    {
        // addEvent(callback, delay, ...)
        var globalState = _luaEnvironment.GetLuaState();
        if (globalState.IsNull)
        {
            _logger.Error("No valid script interface!");
            PushBoolean(luaState, false);
            return 1;
        }

        if (globalState.pointer != luaState.pointer) Lua.XMove(luaState, globalState, Lua.GetTop(luaState));

        var parameters = Lua.GetTop(globalState);
        if (!Lua.IsFunction(globalState, -parameters))
        {
            // -parameters means the first parameter from left to right
            _logger.Error("callback parameter should be a function");
            PushBoolean(luaState, false);
            return 1;
        }

        var eventDesc = new LuaTimerEventDesc();
        for (var i = 0; i < parameters - 2; ++i)
            // -2 because addEvent needs at least two parameters
            eventDesc.Parameters.Add(Lua.Ref(globalState, LUA_REGISTRY_INDEX));

        var delay = int.Max(100, GetNumber<int>(globalState, 2));
        Lua.Pop(globalState, 1);

        eventDesc.Function = Lua.Ref(globalState, LUA_REGISTRY_INDEX);
        eventDesc.ScriptId = GetScriptEnv().GetScriptId();
        eventDesc.ScriptName = GetScriptEnv().GetScriptInterface().GetLoadingScriptName();

        var lastTimerEventId = _luaEnvironment.LastEventTimerId++;

        eventDesc.EventId =
            _scheduler.AddEvent(new SchedulerEvent(delay,
                () => { _luaEnvironment.ExecuteTimerEvent(lastTimerEventId); }));

        _luaEnvironment.TimerEvents.Add(lastTimerEventId, eventDesc);

        Lua.PushNumber(luaState, lastTimerEventId);
        return 1;
    }

    private static int LuaStopEvent(LuaState luaState)
    {
        // stopEvent(eventid)
        var globalState = _luaEnvironment.GetLuaState();
        if (globalState.IsNull)
        {
            _logger.Error("No valid script interface!");
            PushBoolean(luaState, false);
            return 1;
        }

        var eventId = GetNumber<uint>(luaState, 1);

        if (!_luaEnvironment.TimerEvents.TryGetValue(eventId, out var timerEventDesc))
        {
            PushBoolean(luaState, false);
            return 1;
        }

        _luaEnvironment.TimerEvents.Remove(eventId);

        _scheduler.CancelEvent(timerEventDesc.EventId);

        Lua.UnRef(globalState, LUA_REGISTRY_INDEX, timerEventDesc.Function);

        foreach (var parameter in timerEventDesc.Parameters) Lua.UnRef(globalState, LUA_REGISTRY_INDEX, parameter);

        PushBoolean(luaState, true);
        return 1;
    }

    private static int LuaSendChannelMessage(LuaState luaState)
    {
        // sendChannelMessage(channelId, type, message)
        var globalState = _luaEnvironment.GetLuaState();

        var channelId = GetNumber<ushort>(luaState, 1);
        if (!_chatChannelStore.TryGetValue(channelId, out var channel) || channel is null)
        {
            PushBoolean(luaState, false);
            return 1;
        }

        var type = GetNumber<SpeakClassesType>(luaState, 2);
        var message = GetString(luaState, 3);

        channel.WriteMessage(message, out var cancelMessage, (SpeechType)type);
        PushBoolean(luaState, true);
        return 1;
    }

    private static int LuaGetWorldTime(LuaState luaState)
    {
        // getWorldTime()
        Lua.PushNumber(luaState, _gameServer.LightHour);
        return 1;
    }

    private static int LuaGetWorldLight(LuaState luaState)
    {
        // getWorldLight()
        Lua.PushNumber(luaState, _gameServer.LightLevel);
        Lua.PushNumber(luaState, _gameServer.LightColor);
        return 2;
    }

    private static int LuaCreateCombatArea(LuaState L)
    {
        // createCombatArea( {area}, <optional> {extArea} )
        return Lua.GetTop(L);
    }

    /// <summary>
    /// doAreaCombatHealth(cid, type, pos, area, min, max, effect)
    /// Essential function for Pokemon moves like PokeDashPota
    /// </summary>
    private static int LuaDoAreaCombatHealth(LuaState L)
    {
        try
        {
            // Get parameters
            var creatureId = (uint)Lua.ToNumber(L, 1);
            var combatType = (int)Lua.ToNumber(L, 2);
            var position = GetPosition(L, 3);
            var areaId = (int)Lua.ToNumber(L, 4);
            var minDamage = (int)Lua.ToNumber(L, 5);
            var maxDamage = (int)Lua.ToNumber(L, 6);
            var effect = (int)Lua.ToNumber(L, 7);

            // Get caster creature
            if (!_gameCreatureManager.TryGetCreature(creatureId, out var caster))
            {
                Lua.PushBoolean(L, false);
                return 1;
            }

            // Get target tile and creature
            var tile = _map.GetTile(position);
            if (tile?.TopCreatureOnStack == null)
            {
                Lua.PushBoolean(L, false);
                return 1;
            }

            var target = tile.TopCreatureOnStack;
            if (target is not ICombatActor combatTarget)
            {
                Lua.PushBoolean(L, false);
                return 1;
            }

            // Calculate random damage between min and max
            var random = new Random();
            var damage = random.Next(minDamage, maxDamage + 1);

            if (damage > 0)
            {
                // Apply damage
                var combatDamage = new CombatDamage((ushort)damage, (DamageType)combatType);
                var damageList = new CombatDamageList(combatDamage);
                combatTarget.TakeDamage(caster, damageList);
            }
            else if (damage < 0)
            {
                // Apply healing (negative damage)
                combatTarget.Heal((ushort)Math.Abs(damage), caster);
            }

            // TODO: Send magic effect if needed
            // SendMagicEffect(position, (EffectT)effect);

            Lua.PushBoolean(L, true);
            return 1;
        }
        catch (Exception ex)
        {
            _logger?.Error(ex, "Error in doAreaCombatHealth");
            Lua.PushBoolean(L, false);
            return 1;
        }
    }

    /// <summary>
    /// doTargetCombatHealth(cid, target, type, min, max, effect)
    /// Essential function for Pokemon moves like PokeDashPota
    /// </summary>
    private static int LuaDoTargetCombatHealth(LuaState L)
    {
        try
        {
            // Get parameters
            var creatureId = (uint)Lua.ToNumber(L, 1);
            var targetId = (uint)Lua.ToNumber(L, 2);
            var combatType = (int)Lua.ToNumber(L, 3);
            var minDamage = (int)Lua.ToNumber(L, 4);
            var maxDamage = (int)Lua.ToNumber(L, 5);
            var effect = (int)Lua.ToNumber(L, 6);

            // Get caster creature
            if (!_gameCreatureManager.TryGetCreature(creatureId, out var caster))
            {
                Lua.PushBoolean(L, false);
                return 1;
            }

            // Get target creature
            if (!_gameCreatureManager.TryGetCreature(targetId, out var target) || target is not ICombatActor combatTarget)
            {
                Lua.PushBoolean(L, false);
                return 1;
            }

            // Calculate random damage between min and max
            var random = new Random();
            var damage = random.Next(minDamage, maxDamage + 1);

            if (damage > 0)
            {
                // Apply damage
                var combatDamage = new CombatDamage((ushort)damage, (DamageType)combatType);
                var damageList = new CombatDamageList(combatDamage);
                combatTarget.TakeDamage(caster, damageList);
            }
            else if (damage < 0)
            {
                // Apply healing (negative damage)
                combatTarget.Heal((ushort)Math.Abs(damage), caster);
            }

            // TODO: Send magic effect if needed
            // SendMagicEffect(target.Location, (EffectT)effect);

            Lua.PushBoolean(L, true);
            return 1;
        }
        catch (Exception ex)
        {
            _logger?.Error(ex, "Error in doTargetCombatHealth");
            Lua.PushBoolean(L, false);
            return 1;
        }
    }

    /// <summary>
    /// doSendMagicEffect(position, effect)
    /// Essential function for Pokemon move effects like PokeDashPota
    /// </summary>
    private static int LuaDoSendMagicEffect(LuaState L)
    {
        // Get parameters
        var position = GetPosition(L, 1);
        var effect = (int)Lua.ToNumber(L, 2);

        // TODO: Implement magic effect sending using existing effect system
        // For now, return true to prevent script errors
        Lua.PushBoolean(L, true);
        return 1;
    }
}