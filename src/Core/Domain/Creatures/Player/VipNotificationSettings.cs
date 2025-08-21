using Domain.Common.Contracts.Creatures.Players;

namespace Domain.Creatures.Player;

/// <summary>
/// Implementation of VIP notification settings that control how and when notifications are sent for VIP group members.
/// Provides granular control over notification preferences with sensible defaults.
/// </summary>
public class VipNotificationSettings : IVipNotificationSettings
{
    /// <summary>
    /// Gets or sets whether to show notifications when VIP group members come online.
    /// Default: true
    /// </summary>
    public bool NotifyOnLogin { get; set; } = true;

    /// <summary>
    /// Gets or sets whether to show notifications when VIP group members go offline.
    /// Default: false (to reduce spam)
    /// </summary>
    public bool NotifyOnLogout { get; set; } = false;

    /// <summary>
    /// Gets or sets whether to play sound effects for VIP notifications.
    /// Default: true
    /// </summary>
    public bool PlaySounds { get; set; } = true;

    /// <summary>
    /// Gets or sets whether to show system messages for VIP status changes.
    /// Default: true
    /// </summary>
    public bool ShowSystemMessages { get; set; } = true;

    /// <summary>
    /// Gets or sets whether to highlight VIP group members in the VIP list.
    /// Default: true
    /// </summary>
    public bool HighlightMembers { get; set; } = true;

    /// <summary>
    /// Gets or sets whether to show popup notifications for VIP events.
    /// Default: false (to avoid being intrusive)
    /// </summary>
    public bool ShowPopupNotifications { get; set; } = false;

    /// <summary>
    /// Gets or sets the notification priority level for this VIP group.
    /// Higher values indicate higher priority. Default: 1
    /// </summary>
    public int NotificationPriority { get; set; } = 1;

    /// <summary>
    /// Initializes a new instance of VipNotificationSettings with default values.
    /// </summary>
    public VipNotificationSettings()
    {
    }

    /// <summary>
    /// Initializes a new instance of VipNotificationSettings with specified values.
    /// </summary>
    /// <param name="notifyOnLogin">Whether to notify on login</param>
    /// <param name="notifyOnLogout">Whether to notify on logout</param>
    /// <param name="playSounds">Whether to play notification sounds</param>
    /// <param name="showSystemMessages">Whether to show system messages</param>
    /// <param name="highlightMembers">Whether to highlight members</param>
    /// <param name="showPopupNotifications">Whether to show popup notifications</param>
    /// <param name="notificationPriority">Notification priority level</param>
    public VipNotificationSettings(
        bool notifyOnLogin = true,
        bool notifyOnLogout = false,
        bool playSounds = true,
        bool showSystemMessages = true,
        bool highlightMembers = true,
        bool showPopupNotifications = false,
        int notificationPriority = 1)
    {
        NotifyOnLogin = notifyOnLogin;
        NotifyOnLogout = notifyOnLogout;
        PlaySounds = playSounds;
        ShowSystemMessages = showSystemMessages;
        HighlightMembers = highlightMembers;
        ShowPopupNotifications = showPopupNotifications;
        NotificationPriority = notificationPriority;
    }

    /// <summary>
    /// Creates a copy of the current notification settings.
    /// </summary>
    /// <returns>A new instance with the same settings</returns>
    public IVipNotificationSettings Clone()
    {
        return new VipNotificationSettings(
            NotifyOnLogin,
            NotifyOnLogout,
            PlaySounds,
            ShowSystemMessages,
            HighlightMembers,
            ShowPopupNotifications,
            NotificationPriority
        );
    }
}
