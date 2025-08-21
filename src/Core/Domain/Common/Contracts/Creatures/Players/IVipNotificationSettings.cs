namespace Domain.Common.Contracts.Creatures.Players;

/// <summary>
/// Interface for VIP notification settings that control how and when notifications are sent for VIP group members.
/// Provides granular control over notification preferences for VIP groups.
/// </summary>
public interface IVipNotificationSettings
{
    /// <summary>
    /// Gets or sets whether to show notifications when VIP group members come online.
    /// </summary>
    bool NotifyOnLogin { get; set; }

    /// <summary>
    /// Gets or sets whether to show notifications when VIP group members go offline.
    /// </summary>
    bool NotifyOnLogout { get; set; }

    /// <summary>
    /// Gets or sets whether to play sound effects for VIP notifications.
    /// </summary>
    bool PlaySounds { get; set; }

    /// <summary>
    /// Gets or sets whether to show system messages for VIP status changes.
    /// </summary>
    bool ShowSystemMessages { get; set; }

    /// <summary>
    /// Gets or sets whether to highlight VIP group members in the VIP list.
    /// </summary>
    bool HighlightMembers { get; set; }

    /// <summary>
    /// Gets or sets whether to show popup notifications for VIP events.
    /// </summary>
    bool ShowPopupNotifications { get; set; }

    /// <summary>
    /// Gets or sets the notification priority level for this VIP group.
    /// Higher values indicate higher priority.
    /// </summary>
    int NotificationPriority { get; set; }

    /// <summary>
    /// Creates a copy of the current notification settings.
    /// </summary>
    /// <returns>A new instance with the same settings</returns>
    IVipNotificationSettings Clone();
}
