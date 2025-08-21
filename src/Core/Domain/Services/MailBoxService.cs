using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PoriginsServer.Game.Core.Domain.Common.Contracts.Services;
using PoriginsServer.Game.Core.Domain.Entities.MailBox;

namespace PoriginsServer.Game.Core.Domain.Services;

public class MailBoxService : IMailBoxService
{
    private readonly DbContext _context;
    private readonly ILogger<MailBoxService> _logger;

    public MailBoxService(DbContext context, ILogger<MailBoxService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<MailBox> GetOrCreateMailBoxAsync(uint playerId)
    {
        try
        {
            var mailBox = await _context.Set<MailBox>()
                .Include(m => m.Items)
                .FirstOrDefaultAsync(m => m.PlayerId == playerId);

            if (mailBox == null)
            {
                mailBox = new MailBox
                {
                    PlayerId = playerId,
                    MaxItems = 100
                };

                _context.Set<MailBox>().Add(mailBox);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created new mailbox for player {PlayerId}", playerId);
            }

            return mailBox;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating/getting mailbox for player {PlayerId}", playerId);
            throw;
        }
    }

    public async Task<bool> AddItemToMailBoxAsync(uint playerId, ushort itemId, uint count = 1, string? attributes = null, string? message = null, string sender = "System")
    {
        try
        {
            var mailBox = await GetOrCreateMailBoxAsync(playerId);

            if (mailBox.Items.Count >= mailBox.MaxItems)
            {
                _logger.LogWarning("Mailbox is full for player {PlayerId}", playerId);
                return false;
            }

            var mailItem = new MailItem
            {
                MailBoxId = mailBox.Id,
                PlayerId = playerId,
                ItemId = itemId,
                Amount = (byte)count,
                Attributes = attributes,
                Message = message,
                SenderName = sender
            };

            _context.Set<MailItem>().Add(mailItem);
            mailBox.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Added item {ItemId} (count: {Count}) to mailbox for player {PlayerId} with message: {Message}", 
                itemId, count, playerId, message);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding item to mailbox for player {PlayerId}", playerId);
            return false;
        }
    }

    public async Task<IEnumerable<MailItem>> GetMailBoxItemsAsync(uint playerId)
    {
        try
        {
            var mailBox = await GetOrCreateMailBoxAsync(playerId);
            return mailBox.Items.OrderBy(i => i.CreatedAt);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting mailbox items for player {PlayerId}", playerId);
            return Enumerable.Empty<MailItem>();
        }
    }

    public async Task<bool> RemoveItemFromMailBoxAsync(uint playerId, int mailItemId, uint count = 1)
    {
        try
        {
            var mailItem = await _context.Set<MailItem>()
                .Include(m => m.MailBox)
                .FirstOrDefaultAsync(m => m.Id == mailItemId && m.MailBox.PlayerId == playerId);

            if (mailItem == null)
            {
                _logger.LogWarning("Mail item {MailItemId} not found for player {PlayerId}", mailItemId, playerId);
                return false;
            }

            if (mailItem.Amount <= count)
            {
                // Remove entire item
                _context.Set<MailItem>().Remove(mailItem);
            }
            else
            {
                // Reduce count
                mailItem.Amount -= (byte)count;
            }

            mailItem.MailBox.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Removed {Count} of item {ItemId} from mailbox for player {PlayerId}", count, mailItem.ItemId, playerId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing item from mailbox for player {PlayerId}", playerId);
            return false;
        }
    }

    public async Task<bool> MarkMailAsReadAsync(int mailItemId)
    {
        try
        {
            var mailItem = await _context.Set<MailItem>().FindAsync(mailItemId);
            
            if (mailItem == null)
            {
                _logger.LogWarning("Mail item {MailItemId} not found", mailItemId);
                return false;
            }

            // Note: MailItem doesn't have IsRead property in current schema
            // This would need to be added to the entity if read status tracking is needed
            // For now, we'll just update the mailbox timestamp
            var mailBox = await _context.Set<MailBox>().FindAsync(mailItem.MailBoxId);
            if (mailBox != null)
            {
                mailBox.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking mail as read for mail item {MailItemId}", mailItemId);
            return false;
        }
    }

    public async Task<bool> HasMailBoxSpaceAsync(uint playerId, int itemCount = 1)
    {
        try
        {
            var mailBox = await GetOrCreateMailBoxAsync(playerId);
            return mailBox.Items.Count + itemCount <= mailBox.MaxItems;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking mailbox space for player {PlayerId}", playerId);
            return false;
        }
    }

    public async Task<int> GetUnreadMailCountAsync(uint playerId)
    {
        try
        {
            var mailBox = await GetOrCreateMailBoxAsync(playerId);
            // Note: Since MailItem doesn't have IsRead property, returning total count
            // In a full implementation, you would count only unread items
            return mailBox.Items.Count;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting unread mail count for player {PlayerId}", playerId);
            return 0;
        }
    }
}
