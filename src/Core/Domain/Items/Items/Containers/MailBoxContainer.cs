using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types;
using Domain.Common.Location.Structs;
using Domain.Items.Items.Containers.Container;
using PoriginsServer.Game.Core.Domain.Common.Contracts.Services;
using PoriginsServer.Game.Core.Domain.Entities.MailBox;

namespace Domain.Items.Items.Containers;

/// <summary>
/// Represents a mailbox container that can receive items and messages
/// Based on Canary mailbox system but implemented in C#
/// </summary>
public class MailBoxContainer : Domain.Items.Items.Containers.Container.Container, IMailBox
{
    private readonly IMailBoxService _mailBoxService;
    private readonly uint _playerId;
    
    public const uint MAX_MAIL_ITEMS = 100;

    public MailBoxContainer(IItemType type, Location location, uint playerId, IMailBoxService mailBoxService) 
        : base(type, location)
    {
        _playerId = playerId;
        _mailBoxService = mailBoxService;
    }

    public override string GetLookText(bool isClose = false, bool showInternalDetails = false)
    {
        var baseText = base.GetLookText(isClose, showInternalDetails);
        var unreadCount = GetUnreadMailCount();
        var totalCount = Items.Count;
        
        if (unreadCount > 0)
        {
            return $"{baseText}\nYou have {unreadCount} unread messages ({totalCount}/{MAX_MAIL_ITEMS} total).";
        }
        else
        {
            return $"{baseText}\nYour mailbox ({totalCount}/{MAX_MAIL_ITEMS}).";
        }
    }

    /// <summary>
    /// Loads mail items from database into the container
    /// </summary>
    public async Task LoadMailItemsAsync()
    {
        var mailItems = await _mailBoxService.GetMailBoxItemsAsync(_playerId);
        
        foreach (var mailItem in mailItems)
        {
            var item = CreateItemFromMailItem(mailItem);
            if (item != null)
            {
                AddItem(item);
            }
        }
    }

    /// <summary>
    /// Adds an item to the mailbox with a message
    /// </summary>
    public async Task<bool> AddMailItemAsync(IItem item, string? message = null, string sender = "System")
    {
        if (Items.Count >= MAX_MAIL_ITEMS)
            return false;

        var success = await _mailBoxService.AddItemToMailBoxAsync(
            playerId: _playerId,
            itemId: item.Metadata.ServerId,
            count: item.Amount,
            attributes: SerializeItemAttributes(item),
            message: message,
            sender: sender
        );

        if (success)
        {
            AddItem(item);
        }

        return success;
    }

    public virtual async Task<bool> RemoveMailItemAsync(IItem item, byte amount = 1)
    {
        // Basic mail item removal logic would go here
        // For now, return true as placeholder
        return true;
    }

    private IItem? CreateItemFromMailItem(MailItem mailItem)
    {
        // Create item from mail data
        // This should use your item factory to create the actual item
        // For now, return null as placeholder
        return null;
    }

    private string? SerializeItemAttributes(IItem item)
    {
        if (item.Attributes?.ToDictionaryCustom<string, object>()?.Any() != true)
            return null;

        var attributes = new List<string>();
        
        foreach (var attr in item.Attributes.ToDictionaryCustom<string, object>())
        {
            attributes.Add($"{attr.Key}:{attr.Value}");
        }

        return attributes.Count > 0 ? string.Join(";", attributes) : null;
    }

    private int GetUnreadMailCount()
    {
        // In a full implementation, this would query the database for unread count
        // For now, return 0 as placeholder
        return 0;
    }

    public static bool IsApplicable(IItemType type)
    {
        // Mailbox item IDs from Tibia
        var mailboxIds = new[] { 2593, 2595, 3981, 3982 };
        return mailboxIds.Contains(type.ServerId);
    }
}

/// <summary>
/// Interface for mailboxes
/// </summary>
public interface IMailBox
{
    Task LoadMailItemsAsync();
    Task<bool> AddMailItemAsync(IItem item, string? message = null, string sender = "System");
}
