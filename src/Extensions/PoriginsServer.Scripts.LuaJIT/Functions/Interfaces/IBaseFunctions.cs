using LuaNET;

namespace PoriginsServer.Scripts.LuaJIT.Functions.Interfaces;

public interface IBaseFunctions
{
    void Init(LuaState luaState);
}