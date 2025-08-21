using Microsoft.Extensions.DependencyInjection;
using PoriginsServer.Server.Routines.Channels;
using PoriginsServer.Server.Routines.Creatures;
using PoriginsServer.Server.Routines.Items;
using PoriginsServer.Server.Routines.Persistence;
using PoriginsServer.Server.Routines.World;

namespace Standalone.IoC.Modules;

public static class JobInjection
{
    public static IServiceCollection AddJobs(this IServiceCollection builder)
    {
        //todo: inherit these jobs from interface and register by implementation
        builder.AddSingleton<GameCreatureRoutine>();
        builder.AddSingleton<GameItemRoutine>();
        builder.AddSingleton<GameChatChannelRoutine>();
        builder.AddSingleton<PlayerPersistenceRoutine>();
        builder.AddSingleton<GameWorldRoutine>();
        return builder;
    }
}