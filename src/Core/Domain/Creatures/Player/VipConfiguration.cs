using System;
using System.Collections.Generic;
using Domain.Common.Contracts.Creatures.Players;

namespace Domain.Creatures.Player;

/// <summary>
/// Concrete implementation of VIP configuration
/// </summary>
public class VipConfiguration : IVipConfiguration
{
    public VipConfiguration()
    {
        // Default settings based on modern Tibia
        ShowOnlineNotifications = true;
        ShowOfflineNotifications = false;
        NotifyOnLogin = true;
        NotifyOnLogout = false;
        PlaySoundOnLogin = true;
        PlaySoundOnLogout = false;
        PlaySoundOnNotification = true;
        ShowVipInChat = false;
        MaxVipEntries = 200;
        GroupsEnabled = true;
        AutoSortByStatus = true;
        SortByStatus = true;
        SortByGroup = false;
        GroupNotifications = new Dictionary<byte, VipGroupNotificationSettings>();
        
        // Default group notification settings
        SetDefaultGroupNotifications();
    }

    public bool ShowOnlineNotifications { get; set; }
    public bool ShowOfflineNotifications { get; set; }
    public bool NotifyOnLogin { get; set; }
    public bool NotifyOnLogout { get; set; }
    public bool PlaySoundOnLogin { get; set; }
    public bool PlaySoundOnLogout { get; set; }
    public bool PlaySoundOnNotification { get; set; }
    public bool ShowVipInChat { get; set; }
    public ushort MaxVipEntries { get; set; }
    public bool GroupsEnabled { get; set; }
    public bool AutoSortByStatus { get; set; }
    public bool SortByStatus { get; set; }
    public bool SortByGroup { get; set; }
    public Dictionary<byte, VipGroupNotificationSettings> GroupNotifications { get; }

    /// <summary>
    /// Set notification settings for a specific group
    /// </summary>
    public void SetGroupNotifications(byte groupId, VipGroupNotificationSettings settings)
    {
        GroupNotifications[groupId] = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    /// <summary>
    /// Get notification settings for a specific group
    /// </summary>
    public VipGroupNotificationSettings GetGroupNotifications(byte groupId)
    {
        if (GroupNotifications.TryGetValue(groupId, out var settings))
        {
            return settings;
        }

        // Return default settings if not found
        var defaultSettings = new VipGroupNotificationSettings();
        GroupNotifications[groupId] = defaultSettings;
        return defaultSettings;
    }

    /// <summary>
    /// Reset to default settings
    /// </summary>
    public void ResetToDefaults()
    {
        ShowOnlineNotifications = true;
        ShowOfflineNotifications = false;
        PlaySoundOnLogin = true;
        PlaySoundOnLogout = false;
        ShowVipInChat = false;
        AutoSortByStatus = true;
        
        GroupNotifications.Clear();
        SetDefaultGroupNotifications();
    }

    private void SetDefaultGroupNotifications()
    {
        // Default group (0) - standard notifications
        GroupNotifications[0] = new VipGroupNotificationSettings
        {
            EnableNotifications = true,
            PlaySounds = true,
            ShowInChat = false,
            Priority = NotificationPriority.Normal
        };
    }

    /// <summary>
    /// Validate configuration settings
    /// </summary>
    public bool IsValid(out string errorMessage)
    {
        errorMessage = string.Empty;

        if (MaxVipEntries == 0)
        {
            errorMessage = "MaxVipEntries must be greater than 0";
            return false;
        }

        if (MaxVipEntries > 1000)
        {
            errorMessage = "MaxVipEntries cannot exceed 1000";
            return false;
        }

        return true;
    }
}
