using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PoriginsServer.Game.Core.Domain.Common.Contracts.Services;
using PoriginsServer.Game.Core.Domain.Entities.Depot;

namespace PoriginsServer.Game.Core.Domain.Services;

public class DepotService : IDepotService
{
    private readonly DbContext _context;
    private readonly ILogger<DepotService> _logger;

    public DepotService(DbContext context, ILogger<DepotService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<DepotLocker> GetOrCreateDepotLockerAsync(uint playerId, ushort depotId = DepotLocker.MAIN_DEPOT_ID)
    {
        try
        {
            var depot = await _context.Set<DepotLocker>()
                .Include(d => d.Chests)
                .ThenInclude(c => c.Items)
                .FirstOrDefaultAsync(d => d.PlayerId == playerId);

            if (depot == null)
            {
                depot = new DepotLocker
                {
                    PlayerId = playerId,
                    DepotId = depotId,
                    IsMainDepot = depotId == DepotLocker.MAIN_DEPOT_ID
                };

                // Create default depot chests
                for (byte i = 0; i < DepotLocker.DEFAULT_CHEST_COUNT; i++)
                {
                    depot.Chests.Add(new DepotChest
                    {
                        PlayerId = playerId,
                        DepotId = (ushort)(i + 1),
                        MaxItems = DepotLocker.MAX_DEPOT_ITEMS
                    });
                }

                _context.Set<DepotLocker>().Add(depot);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created new depot locker for player {PlayerId} with depot ID {DepotId}", playerId, depotId);
            }

            return depot;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating/getting depot locker for player {PlayerId}", playerId);
            throw;
        }
    }

    public async Task<IEnumerable<DepotChest>> GetDepotChestsAsync(uint playerId, ushort depotId = DepotLocker.MAIN_DEPOT_ID)
    {
        try
        {
            var depot = await GetOrCreateDepotLockerAsync(playerId, depotId);
            return depot.Chests.Where(c => c.DepotId == depotId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting depot chests for player {PlayerId}", playerId);
            throw;
        }
    }

    public async Task<bool> AddItemToDepotAsync(uint playerId, ushort itemId, uint count = 1, string? attributes = null, ushort depotId = DepotLocker.MAIN_DEPOT_ID)
    {
        try
        {
            var depotLocker = await GetOrCreateDepotLockerAsync(playerId, depotId);
            
            // Find the first chest with available space
            var availableChest = depotLocker.Chests.FirstOrDefault(c => c.CanAddItem());
            
            if (availableChest == null)
            {
                _logger.LogWarning("No available space in depot for player {PlayerId}", playerId);
                return false;
            }

            // Find next available slot
            var usedSlots = availableChest.Items.Select(i => i.Slot).ToHashSet();
            byte nextSlot = 0;
            while (usedSlots.Contains(nextSlot))
            {
                nextSlot++;
            }

            var depotItem = new DepotItem
            {
                DepotChestId = availableChest.Id,
                ItemId = itemId,
                Count = count,
                Slot = nextSlot,
                Attributes = attributes
            };

            _context.Set<DepotItem>().Add(depotItem);
            availableChest.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Added item {ItemId} (count: {Count}) to depot for player {PlayerId}", itemId, count, playerId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding item to depot for player {PlayerId}", playerId);
            return false;
        }
    }

    public async Task<bool> RemoveItemFromDepotAsync(uint playerId, Guid depotItemId, uint count = 1)
    {
        try
        {
            var depotItem = await _context.Set<DepotItem>()
                .Include(d => d.DepotChest)
                .FirstOrDefaultAsync(d => d.Id == depotItemId && d.DepotChest.PlayerId == playerId);

            if (depotItem == null)
            {
                _logger.LogWarning("Depot item {DepotItemId} not found for player {PlayerId}", depotItemId, playerId);
                return false;
            }

            if (depotItem.Count <= count)
            {
                // Remove entire item
                _context.Set<DepotItem>().Remove(depotItem);
            }
            else
            {
                // Reduce count
                depotItem.Count -= count;
            }

            depotItem.DepotChest.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Removed {Count} of item {ItemId} from depot for player {PlayerId}", count, depotItem.ItemId, playerId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing item from depot for player {PlayerId}", playerId);
            return false;
        }
    }

    public async Task<int> GetAvailableDepotSlotsAsync(uint playerId, ushort depotId = DepotLocker.MAIN_DEPOT_ID)
    {
        try
        {
            var depotChests = await GetDepotChestsAsync(playerId, depotId);
            var totalSlots = depotChests.Sum(c => (int)c.MaxItems);
            var usedSlots = depotChests.Sum(c => c.Items.Count);
            
            return totalSlots - usedSlots;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available depot slots for player {PlayerId}", playerId);
            return 0;
        }
    }

    public async Task<bool> HasDepotSpaceAsync(uint playerId, int itemCount = 1, ushort depotId = DepotLocker.MAIN_DEPOT_ID)
    {
        try
        {
            var availableSlots = await GetAvailableDepotSlotsAsync(playerId, depotId);
            return availableSlots >= itemCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking depot space for player {PlayerId}", playerId);
            return false;
        }
    }
}
