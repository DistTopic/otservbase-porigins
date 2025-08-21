using Microsoft.Extensions.DependencyInjection;

namespace PoriginsServer.Shared.IoC.Modules;

public static class GuildCommandInjection
{
    public static IServiceCollection AddGuildCommands(this IServiceCollection builder)
    {
        // Guild system now uses Lua scripts instead of C# commands
        return builder;
    }
}
