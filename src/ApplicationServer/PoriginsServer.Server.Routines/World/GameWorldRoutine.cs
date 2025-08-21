using Domain.World;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Tasks;

namespace PoriginsServer.Server.Routines.World;

public class GameWorldRoutine(IGameServer game, Domain.World.World world)
{
    public void StartChecking()
    {
        game.Scheduler.AddEvent(new SchedulerEvent(WorldLight.EVENT_WORLD_LIGHT_INTERVAL, StartChecking));
        world.WorldLight.UpdateWorldLightState();
    }
}