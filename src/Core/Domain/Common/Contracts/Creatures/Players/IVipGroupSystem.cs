namespace Domain.Common.Contracts.Creatures.Players;

// Event delegates for VIP groups system
public delegate void VipGroupCreated(IPlayer player, IVipGroup group);
public delegate void VipGroupRemoved(IPlayer player, byte groupId);
public delegate void VipGroupEdited(IPlayer player, IVipGroup group);
public delegate void VipPlayerMovedToGroup(IPlayer player, uint playerId, byte fromGroupId, byte toGroupId);
public delegate void VipPlayerStatusChanged(IPlayer player, IVipStatus vipStatus);
public delegate void VipConfigurationChanged(IPlayer player, IVipConfiguration configuration);

/// <summary>
/// Enhanced VIP system with group support and modern Tibia features
/// </summary>
public interface IVipGroupSystem : IVip
{
    /// <summary>
    /// Dictionary of VIP groups by group ID
    /// </summary>
    Dictionary<byte, IVipGroup> Groups { get; }
    
    /// <summary>
    /// VIP status information by player ID
    /// </summary>
    Dictionary<uint, IVipStatus> VipStatuses { get; }
    
    /// <summary>
    /// VIP configuration settings
    /// </summary>
    IVipConfiguration Configuration { get; }
    
    /// <summary>
    /// Default group ID (ungrouped VIPs)
    /// </summary>
    byte DefaultGroupId { get; }
    
    /// <summary>
    /// Maximum number of groups allowed
    /// </summary>
    byte MaxGroups { get; }
    
    /// <summary>
    /// Maximum number of VIPs per group
    /// </summary>
    ushort MaxVipsPerGroup { get; }
    
    /// <summary>
    /// Create a new VIP group
    /// </summary>
    bool CreateGroup(string name, byte iconId = 0);
    
    /// <summary>
    /// Remove a VIP group and move all members to default group
    /// </summary>
    bool RemoveGroup(byte groupId);
    
    /// <summary>
    /// Edit an existing VIP group
    /// </summary>
    bool EditGroup(byte groupId, string newName, byte newIconId);
    
    /// <summary>
    /// Move a VIP player to a different group
    /// </summary>
    bool MovePlayerToGroup(uint playerId, byte groupId);
    
    /// <summary>
    /// Get the group a player belongs to
    /// </summary>
    IVipGroup GetPlayerGroup(uint playerId);
    
    /// <summary>
    /// Get group by ID
    /// </summary>
    IVipGroup GetGroup(byte groupId);
    
    /// <summary>
    /// Get all groups ordered by ID
    /// </summary>
    IEnumerable<IVipGroup> GetAllGroups();
    
    /// <summary>
    /// Get next available group ID
    /// </summary>
    byte GetNextGroupId();
    
    /// <summary>
    /// Add player to VIP with specific group
    /// </summary>
    bool AddToVip(IPlayer player, byte groupId);
    
    /// <summary>
    /// Get VIP status information
    /// </summary>
    IVipStatus GetVipStatus(uint playerId);
    
    /// <summary>
    /// Update VIP player status (online/offline)
    /// </summary>
    void UpdateVipStatus(uint playerId, bool isOnline);
    
    /// <summary>
    /// Update VIP player information
    /// </summary>
    void UpdateVipInfo(uint playerId, ushort? level, string vocation);
    
    /// <summary>
    /// Set VIP description/note
    /// </summary>
    bool SetVipDescription(uint playerId, string description);
    
    /// <summary>
    /// Get online VIPs in a specific group
    /// </summary>
    IEnumerable<IVipStatus> GetOnlineVipsInGroup(byte groupId);
    
    /// <summary>
    /// Get all VIPs sorted by configuration preference
    /// </summary>
    IEnumerable<IVipStatus> GetSortedVips();
    
    /// <summary>
    /// Update configuration settings
    /// </summary>
    bool UpdateConfiguration(IVipConfiguration configuration);
    
    /// <summary>
    /// Load VIP groups from database (called during player login)
    /// </summary>
    void LoadVipGroups(IEnumerable<(byte GroupId, string GroupName, byte IconId, bool Customizable)> groupsData);
    
    /// <summary>
    /// Load VIP group members from database
    /// </summary>
    void LoadVipGroupMembers(IEnumerable<(byte GroupId, uint VipPlayerId)> membersData);
    
    // Events
    event VipGroupCreated OnGroupCreated;
    event VipGroupRemoved OnGroupRemoved;
    event VipGroupEdited OnGroupEdited;
    event VipPlayerMovedToGroup OnPlayerMovedToGroup;
    event VipPlayerStatusChanged OnVipStatusChanged;
    event VipConfigurationChanged OnConfigurationChanged;
}
