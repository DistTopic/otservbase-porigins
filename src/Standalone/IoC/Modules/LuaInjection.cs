using Microsoft.Extensions.DependencyInjection;
using PoriginsServer.Scripts.LuaJIT;
using PoriginsServer.Scripts.LuaJIT.ScriptServices;
using PoriginsServer.Server.Common.Contracts.Scripts;
using PoriginsServer.Server.Common.Contracts.Scripts.Services;

namespace Standalone.IoC.Modules;

public static class LuaInjection
{
    public static IServiceCollection AddLua(this IServiceCollection builder)
    {
        builder.AddSingleton<IScriptManager, LuaScriptManager>();
        builder.AddSingleton<IActionScriptService, LuaActionScriptService>();
        builder.AddSingleton<ICreatureEventsScriptService, LuaCreatureEventsScriptService>();
        builder.AddSingleton<IGlobalEventsScriptService, LuaGlobalEventsScriptService>();
        builder.AddSingleton<IMoveEventsScriptService, LuaMoveEventsScriptService>();
        builder.AddSingleton<ITalkActionScriptService, LuaTalkActionScriptService>();

        return builder;
    }
}