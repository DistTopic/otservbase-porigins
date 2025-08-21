using PoriginsServer.Game.Core.Domain.Entities.MailBox;

namespace PoriginsServer.Game.Core.Domain.Common.Contracts.Services;

public interface IMailBoxService
{
    /// <summary>
    /// Gets or creates a mailbox for a player
    /// </summary>
    Task<MailBox> GetOrCreateMailBoxAsync(uint playerId);

    /// <summary>
    /// Adds an item to the player's mailbox with a message
    /// </summary>
    Task<bool> AddItemToMailBoxAsync(uint playerId, ushort itemId, uint count = 1, string? attributes = null, string? message = null, string sender = "System");

    /// <summary>
    /// Gets all items in the player's mailbox
    /// </summary>
    Task<IEnumerable<MailItem>> GetMailBoxItemsAsync(uint playerId);

    /// <summary>
    /// Removes an item from the mailbox
    /// </summary>
    Task<bool> RemoveItemFromMailBoxAsync(uint playerId, int mailItemId, uint count = 1);

    /// <summary>
    /// Marks a mail item as read
    /// </summary>
    Task<bool> MarkMailAsReadAsync(int mailItemId);

    /// <summary>
    /// Checks if mailbox has space for new items
    /// </summary>
    Task<bool> HasMailBoxSpaceAsync(uint playerId, int itemCount = 1);

    /// <summary>
    /// Gets unread mail count
    /// </summary>
    Task<int> GetUnreadMailCountAsync(uint playerId);
}
