using PoriginsServer.Game.Core.Domain.Entities.Stash;

namespace PoriginsServer.Game.Core.Domain.Common.Contracts.Services;

public interface IStashService
{
    /// <summary>
    /// Gets all stash items for a player
    /// </summary>
    Task<IEnumerable<StashItem>> GetStashItemsAsync(uint playerId);

    /// <summary>
    /// Adds an item to the player's stash
    /// </summary>
    Task<bool> AddItemToStashAsync(uint playerId, ushort itemId, uint count = 1);

    /// <summary>
    /// Removes an item from the player's stash
    /// </summary>
    Task<bool> RemoveItemFromStashAsync(uint playerId, ushort itemId, uint count = 1);

    /// <summary>
    /// Gets the count of a specific item in the stash
    /// </summary>
    Task<uint> GetStashItemCountAsync(uint playerId, ushort itemId);

    /// <summary>
    /// Checks if stash has space for new items
    /// </summary>
    Task<bool> HasStashSpaceAsync(uint playerId, ushort itemId, uint count = 1);

    /// <summary>
    /// Gets the total number of different item types in stash
    /// </summary>
    Task<int> GetStashItemTypesCountAsync(uint playerId);

    /// <summary>
    /// Transfers items from stash to inventory or depot
    /// </summary>
    Task<bool> WithdrawFromStashAsync(uint playerId, ushort itemId, uint count = 1);
}
