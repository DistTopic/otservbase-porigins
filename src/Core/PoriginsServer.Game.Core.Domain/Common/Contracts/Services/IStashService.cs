using PoriginsServer.Game.Core.Domain.Entities.Depot;

namespace PoriginsServer.Game.Core.Domain.Common.Contracts.Services;

/// <summary>
/// Service for managing player stash system
/// Stash stores stackable items with unlimited capacity
/// </summary>
public interface IStashService
{
    /// <summary>
    /// Gets all items in player's stash
    /// </summary>
    Task<IEnumerable<StashItem>> GetPlayerStashItemsAsync(uint playerId);

    /// <summary>
    /// Adds an item to player's stash
    /// </summary>
    Task<bool> AddItemToStashAsync(uint playerId, ushort itemId, uint count);

    /// <summary>
    /// Removes an item from player's stash
    /// </summary>
    Task<bool> RemoveItemFromStashAsync(uint playerId, ushort itemId, uint count);

    /// <summary>
    /// Gets the count of a specific item in player's stash
    /// </summary>
    Task<uint> GetStashItemCountAsync(uint playerId, ushort itemId);

    /// <summary>
    /// Transfers an item from stash to depot
    /// </summary>
    Task<bool> TransferFromStashToDepotAsync(uint playerId, ushort itemId, uint count, ushort depotId);

    /// <summary>
    /// Transfers an item from depot to stash
    /// </summary>
    Task<bool> TransferFromDepotToStashAsync(uint playerId, ushort itemId, uint count, ushort depotId);
}
