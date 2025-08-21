using System;
using Domain.Common.Contracts.Creatures.Players;

namespace Domain.Creatures.Player;

/// <summary>
/// Concrete implementation of VIP status information
/// </summary>
public class VipStatus : IVipStatus
{
    public VipStatus(uint playerId, string playerName, byte groupId = 0)
    {
        PlayerId = playerId;
        PlayerName = playerName ?? throw new ArgumentNullException(nameof(playerName));
        GroupId = groupId;
        AddedDate = DateTime.UtcNow;
        LastSeen = DateTime.UtcNow;
        StatusFlags = VipStatusFlags.None;
        Description = string.Empty;
    }

    public uint PlayerId { get; }
    
    public string PlayerName { get; }
    
    public bool IsOnline { get; set; }
    
    public DateTime LastSeen { get; set; }
    
    public ushort? Level { get; set; }
    
    public string Vocation { get; set; }
    
    public byte GroupId { get; set; }
    
    public string Description { get; set; }
    
    public DateTime AddedDate { get; }
    
    public VipStatusFlags StatusFlags { get; private set; }

    public void UpdateOnlineStatus(bool isOnline)
    {
        var wasOnline = IsOnline;
        IsOnline = isOnline;
        
        if (isOnline)
        {
            // Player came online
            LastSeen = DateTime.UtcNow;
        }
        else if (wasOnline)
        {
            // Player went offline, update last seen
            LastSeen = DateTime.UtcNow;
        }
    }

    public void UpdatePlayerInfo(ushort? level, string vocation)
    {
        Level = level;
        Vocation = vocation;
    }
    
    public void SetStatusFlag(VipStatusFlags flag, bool enabled)
    {
        if (enabled)
        {
            StatusFlags |= flag;
        }
        else
        {
            StatusFlags &= ~flag;
        }
    }
    
    public bool HasStatusFlag(VipStatusFlags flag)
    {
        return (StatusFlags & flag) == flag;
    }

    public override string ToString()
    {
        var status = IsOnline ? "Online" : $"Offline (last seen: {LastSeen:yyyy-MM-dd HH:mm})";
        return $"{PlayerName} [{PlayerId}] - {status}";
    }
}
