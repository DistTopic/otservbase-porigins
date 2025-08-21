using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PoriginsServer.Game.Core.Domain.Common.Contracts.Services;
using PoriginsServer.Game.Core.Domain.Entities.Stash;

namespace PoriginsServer.Game.Core.Domain.Services;

public class StashService : IStashService
{
    private readonly DbContext _context;
    private readonly ILogger<StashService> _logger;

    public StashService(DbContext context, ILogger<StashService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<StashItem>> GetStashItemsAsync(uint playerId)
    {
        try
        {
            return await _context.Set<StashItem>()
                .Where(s => s.PlayerId == playerId)
                .OrderBy(s => s.SlotPosition)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting stash items for player {PlayerId}", playerId);
            return Enumerable.Empty<StashItem>();
        }
    }

    public async Task<bool> AddItemToStashAsync(uint playerId, ushort itemId, uint count = 1)
    {
        try
        {
            // Check if we can add more of this item
            if (!await HasStashSpaceAsync(playerId, itemId, count))
            {
                _logger.LogWarning("Cannot add {Count} of item {ItemId} to stash for player {PlayerId} - exceeds limits", count, itemId, playerId);
                return false;
            }

            var existingItem = await _context.Set<StashItem>()
                .FirstOrDefaultAsync(s => s.PlayerId == playerId && s.ItemId == itemId);

            if (existingItem != null)
            {
                // Add to existing stack
                existingItem.Amount += (byte)count;
                existingItem.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                // Create new stash item
                var stashItem = new StashItem
                {
                    PlayerId = playerId,
                    ItemId = itemId,
                    Amount = (byte)count
                };
                _context.Set<StashItem>().Add(stashItem);
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Added {Count} of item {ItemId} to stash for player {PlayerId}", count, itemId, playerId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding item to stash for player {PlayerId}", playerId);
            return false;
        }
    }

    public async Task<bool> RemoveItemFromStashAsync(uint playerId, ushort itemId, uint count = 1)
    {
        try
        {
            var stashItem = await _context.Set<StashItem>()
                .FirstOrDefaultAsync(s => s.PlayerId == playerId && s.ItemId == itemId);

            if (stashItem == null || stashItem.Amount < count)
            {
                _logger.LogWarning("Cannot remove {Count} of item {ItemId} from stash for player {PlayerId} - insufficient quantity", count, itemId, playerId);
                return false;
            }

            if (stashItem.Amount == count)
            {
                // Remove entire item
                _context.Set<StashItem>().Remove(stashItem);
            }
            else
            {
                // Reduce count
                stashItem.Amount -= (byte)count;
                stashItem.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Removed {Count} of item {ItemId} from stash for player {PlayerId}", count, itemId, playerId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing item from stash for player {PlayerId}", playerId);
            return false;
        }
    }

    public async Task<uint> GetStashItemCountAsync(uint playerId, ushort itemId)
    {
        try
        {
            var stashItem = await _context.Set<StashItem>()
                .FirstOrDefaultAsync(s => s.PlayerId == playerId && s.ItemId == itemId);

            return stashItem?.Amount ?? 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting stash item count for player {PlayerId}, item {ItemId}", playerId, itemId);
            return 0;
        }
    }

    public async Task<bool> HasStashSpaceAsync(uint playerId, ushort itemId, uint count = 1)
    {
        try
        {
            var existingItem = await _context.Set<StashItem>()
                .FirstOrDefaultAsync(s => s.PlayerId == playerId && s.ItemId == itemId);

            if (existingItem != null)
            {
                // Check if we can add more to existing stack
                return existingItem.Amount + count <= StashItem.MAX_STASH_ITEMS;
            }
            else
            {
                // Check if we can add a new item type
                var itemTypesCount = await GetStashItemTypesCountAsync(playerId);
                return itemTypesCount < StashItem.MAX_DIFFERENT_ITEMS && count <= StashItem.MAX_STASH_ITEMS;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking stash space for player {PlayerId}", playerId);
            return false;
        }
    }

    public async Task<int> GetStashItemTypesCountAsync(uint playerId)
    {
        try
        {
            return await _context.Set<StashItem>()
                .Where(s => s.PlayerId == playerId)
                .CountAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting stash item types count for player {PlayerId}", playerId);
            return 0;
        }
    }

    public async Task<bool> WithdrawFromStashAsync(uint playerId, ushort itemId, uint count = 1)
    {
        try
        {
            // For now, this just removes from stash
            // In a full implementation, this would transfer to inventory or depot
            return await RemoveItemFromStashAsync(playerId, itemId, count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error withdrawing from stash for player {PlayerId}", playerId);
            return false;
        }
    }
}
