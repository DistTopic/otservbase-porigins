using PoriginsServer.Data.InMemory.DataStores;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.World;
using PoriginsServer.Loaders.Interfaces;

namespace PoriginsServer.Loaders.Configurations;

public class ConfigurationLoader : IStartupLoader
{
    private readonly IPathFinder pathFinder;
    private readonly IWalkToMechanism walkToMechanism;

    public ConfigurationLoader(IPathFinder pathFinder, IWalkToMechanism walkToMechanism)
    {
        this.pathFinder = pathFinder;
        this.walkToMechanism = walkToMechanism;
    }

    public void Load()
    {
        GameToolStore.PathFinder = pathFinder;
        GameToolStore.WalkToMechanism = walkToMechanism;
    }
}