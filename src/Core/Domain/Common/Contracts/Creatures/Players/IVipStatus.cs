namespace Domain.Common.Contracts.Creatures.Players;

/// <summary>
/// Enhanced VIP status information based on modern Tibia features
/// </summary>
public interface IVipStatus
{
    /// <summary>
    /// Player ID
    /// </summary>
    uint PlayerId { get; }
    
    /// <summary>
    /// Player name
    /// </summary>
    string PlayerName { get; }
    
    /// <summary>
    /// Player name (alias for compatibility)
    /// </summary>
    string Name => PlayerName;
    
    /// <summary>
    /// Current online status
    /// </summary>
    bool IsOnline { get; set; }
    
    /// <summary>
    /// Last time the player was online
    /// </summary>
    DateTime LastSeen { get; set; }
    
    /// <summary>
    /// Player level (if visible)
    /// </summary>
    ushort? Level { get; set; }
    
    /// <summary>
    /// Player vocation (if visible)
    /// </summary>
    string Vocation { get; set; }
    
    /// <summary>
    /// VIP group ID this player belongs to
    /// </summary>
    byte GroupId { get; set; }
    
    /// <summary>
    /// Custom description/note for this VIP
    /// </summary>
    string Description { get; set; }
    
    /// <summary>
    /// When this VIP was added
    /// </summary>
    DateTime AddedDate { get; }
    
    /// <summary>
    /// VIP status flags
    /// </summary>
    VipStatusFlags StatusFlags { get; }
    
    /// <summary>
    /// Update online status
    /// </summary>
    void UpdateOnlineStatus(bool isOnline);
    
    /// <summary>
    /// Update player information
    /// </summary>
    void UpdatePlayerInfo(ushort? level, string vocation);
}

/// <summary>
/// VIP status flags for enhanced information
/// </summary>
[Flags]
public enum VipStatusFlags
{
    None = 0,
    Premium = 1 << 0,           // Player has premium account
    Guild = 1 << 1,             // Player is in same guild
    Party = 1 << 2,             // Player is in same party
    Trade = 1 << 3,             // Player is available for trading
    PvpProtected = 1 << 4,      // Player is in PvP protection
    Invisible = 1 << 5,         // Player is invisible (GMs)
    Away = 1 << 6,              // Player is away/idle
    DoNotDisturb = 1 << 7       // Player has DND mode enabled
}
