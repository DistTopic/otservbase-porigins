using System;
using System.Collections.Generic;
using Domain.Common.Contracts.Creatures.Players;

namespace Domain.Creatures.Player;

/// <summary>
/// Concrete implementation of a VIP group
/// </summary>
public class VipGroup : IVipGroup
{
    public VipGroup(byte id, string name, byte iconId = 0, bool isCustomizable = true)
    {
        Id = id;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        IconId = iconId;
        IsCustomizable = isCustomizable;
        Members = new HashSet<uint>();
        NotificationSettings = new VipNotificationSettings();
    }

    public byte Id { get; }
    
    public string Name { get; set; }
    
    public byte IconId { get; set; }
    
    public bool IsCustomizable { get; set; }
    
    public HashSet<uint> Members { get; }
    
    public IVipNotificationSettings NotificationSettings { get; set; }
    
    public int MemberCount => Members.Count;

    public bool AddMember(uint playerId)
    {
        return Members.Add(playerId);
    }

    public bool RemoveMember(uint playerId)
    {
        return Members.Remove(playerId);
    }

    public bool HasMember(uint playerId)
    {
        return Members.Contains(playerId);
    }

    public void ClearMembers()
    {
        Members.Clear();
    }

    public override string ToString()
    {
        return $"VipGroup[{Id}]: {Name} ({MemberCount} members)";
    }
}
