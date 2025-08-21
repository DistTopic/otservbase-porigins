using LuaNET;
using Domain.Common.Contracts.Creatures;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Functions.Interfaces;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Scripts.LuaJIT.Functions;

public class MonsterFunctions : LuaScriptInterface, IMonsterFunctions
{
    private static IGameCreatureManager _gameCreatureManager;

    public MonsterFunctions(IGameCreatureManager gameCreatureManager) : base(nameof(MonsterFunctions))
    {
        _gameCreatureManager = gameCreatureManager;
    }

    public void Init(LuaState luaState)
    {
        RegisterSharedClass(luaState, "Monster", "Creature", LuaMonsterCreate);
        RegisterMetaMethod(luaState, "Monster", "__eq", LuaUserdataCompare<IMonster>);
        RegisterMethod(luaState, "Monster", "isMonster", LuaMonsterIsMonster);
        RegisterMethod(luaState, "Monster", "setName", LuaMonsterSetName);
        RegisterMethod(luaState, "Monster", "setCustomName", LuaMonsterSetCustomName);
    }

    private static int LuaMonsterCreate(LuaState luaState)
    {
        // Monster(id or userdata)
        IMonster monster = null;
        if (IsNumber(luaState, 2))
        {
            var id = GetNumber<uint>(luaState, 2);
            _gameCreatureManager.TryGetCreature(id, out var creature);

            if (creature is IMonster)
            {
                monster = creature as IMonster;
            }
            else
            {
                Lua.PushNil(luaState);
                return 1;
            }
        }
        else if (IsUserdata(luaState, 2))
        {
            if (GetUserdataType(luaState, 2) != LuaDataType.Monster)
            {
                Lua.PushNil(luaState);
                return 1;
            }

            monster = GetUserdata<IMonster>(luaState, 2);
        }
        else
        {
            monster = null;
        }

        if (monster is not null)
        {
            PushUserdata(luaState, monster);
            SetMetatable(luaState, -1, "Monster");
        }
        else
        {
            Lua.PushNil(luaState);
        }

        return 1;
    }

    private static int LuaMonsterIsMonster(LuaState luaState)
    {
        // monster:isMonster()
        Lua.PushBoolean(luaState, GetUserdata<IMonster>(luaState, 1) is not null);
        return 1;
    }

    private static int LuaMonsterSetName(LuaState luaState)
    {
        // monster:setName(name)
        var monster = GetUserdata<IMonster>(luaState, 1);
        if (monster is null)
        {
            ReportError(nameof(LuaMonsterSetName), GetErrorDesc(ErrorCodeType.LUA_ERROR_MONSTER_NOT_FOUND));
            return 1;
        }

        var name = GetString(luaState, 2);
        if (string.IsNullOrEmpty(name))
        {
            ReportError(nameof(LuaMonsterSetName), "Name cannot be empty");
            return 1;
        }

        try
        {
            // Try to set the name using reflection
            var monsterType = monster.GetType();
            var nameProperty = monsterType.GetProperty("Name", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (nameProperty != null && nameProperty.CanWrite)
            {
                nameProperty.SetValue(monster, name);
                Lua.PushBoolean(luaState, true);
            }
            else
            {
                Lua.PushBoolean(luaState, false);
            }
        }
        catch (System.Exception ex)
        {
            Lua.PushBoolean(luaState, false);
        }

        return 1;
    }

    private static int LuaMonsterSetCustomName(LuaState luaState)
    {
        // monster:setCustomName(name)
        var monster = GetUserdata<IMonster>(luaState, 1);
        if (monster is null)
        {
            ReportError(nameof(LuaMonsterSetCustomName), GetErrorDesc(ErrorCodeType.LUA_ERROR_MONSTER_NOT_FOUND));
            return 1;
        }

        var name = GetString(luaState, 2);
        if (string.IsNullOrEmpty(name))
        {
            ReportError(nameof(LuaMonsterSetCustomName), "Name cannot be empty");
            return 1;
        }

        // Log the attempt but return false as creatures don't support custom attributes like items
        
        Lua.PushBoolean(luaState, false);
        return 1;
    }
}