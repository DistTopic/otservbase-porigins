using Microsoft.Extensions.DependencyInjection;
using Domain.Depot;
using Domain.Spells;
using Domain.World.Models.Spawns;
using PoriginsServer.Server;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Managers;

namespace Standalone.IoC.Modules;

public static class ManagerInjection
{
    public static IServiceCollection AddManagers(this IServiceCollection builder)
    {
        builder.AddSingleton<IGameServer, GameServer>();
        builder.AddSingleton<IGameCreatureManager, GameCreatureManager>();
        builder.AddSingleton<IDecayableItemManager, DecayableItemManager>();


        builder.AddSingleton<SpawnManager>();
        builder.AddSingleton<DepotManager>();
        builder.AddSingleton<SpellListManager>();
        return builder;
    }
}