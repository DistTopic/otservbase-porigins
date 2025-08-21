using Domain.Common.Contracts.World;
using PoriginsServer.Server.Common.Contracts.Tasks;
using PoriginsServer.Server.Common.Enums;

namespace PoriginsServer.Server.Common.Contracts;

public delegate void OpenServer();

public interface IGameServer
{
    IGameCreatureManager CreatureManager { get; }
    IMap Map { get; }
    IDispatcher Dispatcher { get; }
    IScheduler Scheduler { get; }
    IDecayableItemManager DecayableItemManager { get; }
    GameState State { get; }
    byte LightLevel { get; }
    byte LightColor { get; }
    int LightHour { get; }
    int LightHourDelta { get; }
    IPersistenceDispatcher PersistenceDispatcher { get; }
    void Close();
    void Open();
    event OpenServer OnOpened;
}