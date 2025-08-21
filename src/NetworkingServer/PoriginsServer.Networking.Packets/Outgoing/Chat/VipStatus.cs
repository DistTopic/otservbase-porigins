namespace PoriginsServer.Networking.Packets.Outgoing.Chat;

/// <summary>
/// VIP status enum based on ForgottenServer implementation
/// </summary>
public enum VipStatus : byte
{
    /// <summary>
    /// Player is offline or VIP entry should be removed
    /// </summary>
    Offline = 0,
    
    /// <summary>
    /// Player is online
    /// </summary>
    Online = 1,
    
    /// <summary>
    /// VIP request is pending
    /// </summary>
    Pending = 2,
    
    /// <summary>
    /// Player is in training area
    /// </summary>
    Training = 3
}
