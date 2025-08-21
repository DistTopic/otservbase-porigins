using PoriginsServer.Game.Core.Domain.Entities.Depot;

namespace PoriginsServer.Game.Core.Domain.Common.Contracts.Services;

public interface IDepotService
{
    /// <summary>
    /// Gets or creates a depot locker for a player
    /// </summary>
    Task<DepotLocker> GetOrCreateDepotLockerAsync(uint playerId, ushort depotId = DepotLocker.MAIN_DEPOT_ID);

    /// <summary>
    /// Gets all depot chests for a player's depot locker
    /// </summary>
    Task<IEnumerable<DepotChest>> GetDepotChestsAsync(uint playerId, ushort depotId = DepotLocker.MAIN_DEPOT_ID);

    /// <summary>
    /// Adds an item to the depot
    /// </summary>
    Task<bool> AddItemToDepotAsync(uint playerId, ushort itemId, uint count = 1, string? attributes = null, ushort depotId = DepotLocker.MAIN_DEPOT_ID);

    /// <summary>
    /// Removes an item from the depot
    /// </summary>
    Task<bool> RemoveItemFromDepotAsync(uint playerId, Guid depotItemId, uint count = 1);

    /// <summary>
    /// Gets available space in depot
    /// </summary>
    Task<int> GetAvailableDepotSlotsAsync(uint playerId, ushort depotId = DepotLocker.MAIN_DEPOT_ID);

    /// <summary>
    /// Checks if depot has space for new items
    /// </summary>
    Task<bool> HasDepotSpaceAsync(uint playerId, int itemCount = 1, ushort depotId = DepotLocker.MAIN_DEPOT_ID);
}
