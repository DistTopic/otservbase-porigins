using Domain.Common.Contracts.Creatures.Players;

namespace Domain.Common.Contracts.Creatures.Players;

/// <summary>
/// VIP configuration settings based on modern Tibia features
/// </summary>
public interface IVipConfiguration
{
    /// <summary>
    /// Show online notifications for VIP players
    /// </summary>
    bool ShowOnlineNotifications { get; set; }
    
    /// <summary>
    /// Show offline notifications for VIP players  
    /// </summary>
    bool ShowOfflineNotifications { get; set; }
    
    /// <summary>
    /// Notify when VIP players log in
    /// </summary>
    bool NotifyOnLogin { get; set; }
    
    /// <summary>
    /// Notify when VIP players log out
    /// </summary>
    bool NotifyOnLogout { get; set; }
    
    /// <summary>
    /// Play sound when VIP comes online
    /// </summary>
    bool PlaySoundOnLogin { get; set; }
    
    /// <summary>
    /// Play sound when VIP goes offline
    /// </summary>
    bool PlaySoundOnLogout { get; set; }
    
    /// <summary>
    /// Play sound on notifications
    /// </summary>
    bool PlaySoundOnNotification { get; set; }
    
    /// <summary>
    /// Show VIP status in chat messages
    /// </summary>
    bool ShowVipInChat { get; set; }
    
    /// <summary>
    /// Maximum VIP entries allowed
    /// </summary>
    ushort MaxVipEntries { get; set; }
    
    /// <summary>
    /// VIP groups enabled
    /// </summary>
    bool GroupsEnabled { get; set; }
    
    /// <summary>
    /// Auto-sort VIP list by online status
    /// </summary>
    bool AutoSortByStatus { get; set; }
    
    /// <summary>
    /// Sort VIPs by status (online first)
    /// </summary>
    bool SortByStatus { get; set; }
    
    /// <summary>
    /// Sort VIPs by group
    /// </summary>
    bool SortByGroup { get; set; }
    
    /// <summary>
    /// Group-specific notification settings
    /// </summary>
    Dictionary<byte, VipGroupNotificationSettings> GroupNotifications { get; }
}

/// <summary>
/// Notification settings per VIP group
/// </summary>
public class VipGroupNotificationSettings
{
    public bool EnableNotifications { get; set; } = true;
    public bool PlaySounds { get; set; } = true;
    public bool ShowInChat { get; set; } = false;
    public NotificationPriority Priority { get; set; } = NotificationPriority.Normal;
}

/// <summary>
/// Notification priority levels
/// </summary>
public enum NotificationPriority
{
    Disabled = 0,
    Low = 1,
    Normal = 2,
    High = 3,
    Critical = 4
}
