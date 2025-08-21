namespace Domain.Common.Contracts.Creatures.Players;

/// <summary>
/// Represents a VIP group with customizable properties
/// </summary>
public interface IVipGroup
{
    /// <summary>
    /// Unique identifier for the VIP group
    /// </summary>
    byte Id { get; }
    
    /// <summary>
    /// Display name of the VIP group
    /// </summary>
    string Name { get; set; }
    
    /// <summary>
    /// Icon ID for the group (client-side display)
    /// </summary>
    byte IconId { get; set; }
    
    /// <summary>
    /// Whether this group is customizable by the player
    /// </summary>
    bool IsCustomizable { get; set; }
    
    /// <summary>
    /// List of player IDs in this group
    /// </summary>
    HashSet<uint> Members { get; }
    
    /// <summary>
    /// Notification settings for this group
    /// </summary>
    IVipNotificationSettings NotificationSettings { get; set; }
    
    /// <summary>
    /// Add a player to this group
    /// </summary>
    bool AddMember(uint playerId);
    
    /// <summary>
    /// Remove a player from this group
    /// </summary>
    bool RemoveMember(uint playerId);
    
    /// <summary>
    /// Check if a player is in this group
    /// </summary>
    bool HasMember(uint playerId);
    
    /// <summary>
    /// Clear all members from this group
    /// </summary>
    void ClearMembers();
    
    /// <summary>
    /// Get member count
    /// </summary>
    int MemberCount { get; }
}
