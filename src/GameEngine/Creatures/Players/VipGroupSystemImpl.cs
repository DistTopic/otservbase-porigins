using Domain.Common.Contracts.Creatures.Players;
using Game.Common.Contracts.Items;
using Game.Common.Contracts.Items.Types;
using Game.Common.Helpers;
using Game.Common.Results;
using Game.Common.Parsers;

namespace Game.Creatures.Players;

/// <summary>
/// Enhanced implementation of VIP system with group support and modern features
/// </summary>
public class VipGroupSystemImpl : IVipGroupSystem
{
    private readonly IPlayer _player;
    private readonly Dictionary<uint, IVip> _vips = new();
    private readonly Dictionary<byte, IVipGroup> _groups = new();
    private readonly Dictionary<uint, IVipStatus> _vipStatuses = new();
    private IVipConfiguration _configuration;

    // Constants
    public byte DefaultGroupId => 1;
    public byte MaxGroups => 20;
    public ushort MaxVipsPerGroup => 300;

    // Properties
    public Dictionary<uint, IVip> VipList => _vips;
    public Dictionary<byte, IVipGroup> Groups => _groups;
    public Dictionary<uint, IVipStatus> VipStatuses => _vipStatuses;
    public IVipConfiguration Configuration => _configuration;

    // Events
    public event VipGroupCreated OnGroupCreated;
    public event VipGroupRemoved OnGroupRemoved;
    public event VipGroupEdited OnGroupEdited;
    public event VipPlayerMovedToGroup OnPlayerMovedToGroup;
    public event VipPlayerStatusChanged OnVipStatusChanged;
    public event VipConfigurationChanged OnConfigurationChanged;

    public VipGroupSystemImpl(IPlayer player)
    {
        _player = player;
        _configuration = new VipConfiguration();
        
        // Don't create Default group automatically - VIPs with group_id=1 will appear in "No Group"
    }

    #region IVip Implementation
    
    public bool AddToVip(IPlayer player)
    {
        return AddToVip(player, DefaultGroupId);
    }

    public bool AddToVip(uint playerId, string playerName)
    {
        var vip = new Vip(playerId, playerName, DefaultGroupId);
        return AddToVipInternal(vip);
    }

    public bool AddToVip(IPlayer player, byte groupId)
    {
        // For groupId 1 (No Group), we don't need a group to exist
        if (groupId != 1 && !_groups.ContainsKey(groupId))
            return false;
            
        var vip = new Vip(player.CreatureId, player.Name, groupId);
        return AddToVipInternal(vip);
    }

    private bool AddToVipInternal(IVip vip)
    {
        if (_vips.ContainsKey(vip.PlayerId))
            return false;

        // For groupId 1 (No Group), we don't need to check group limits
        if (vip.GroupId != 1)
        {
            var group = _groups[vip.GroupId];
            if (group.Members.Count >= MaxVipsPerGroup)
                return false;
                
            group.AddMember(vip.PlayerId);
        }

        _vips[vip.PlayerId] = vip;
        
        // Create initial VIP status
        var vipStatus = new VipStatus(vip.PlayerId, vip.PlayerName, false, 0, "", vip.GroupId);
        _vipStatuses[vip.PlayerId] = vipStatus;
        
        OnVipStatusChanged?.Invoke(_player, vipStatus);
        return true;
    }

    public bool RemoveFromVip(uint playerId)
    {
        if (!_vips.TryGetValue(playerId, out var vip))
            return false;

        _vips.Remove(playerId);
        _vipStatuses.Remove(playerId);
        
        // Remove from group
        if (_groups.TryGetValue(vip.GroupId, out var group))
        {
            group.RemoveMember(playerId);
        }

        return true;
    }

    public IVip GetVip(uint playerId)
    {
        return _vips.TryGetValue(playerId, out var vip) ? vip : null;
    }

    public bool IsInVip(uint playerId)
    {
        return _vips.ContainsKey(playerId);
    }

    public bool UpdatePlayerStatus(uint playerId, bool online)
    {
        UpdateVipStatus(playerId, online);
        return true;
    }

    #endregion

    #region Group Management

    public bool CreateGroup(string name, byte iconId = 0)
    {
        if (_groups.Count >= MaxGroups)
            return false;

        if (string.IsNullOrWhiteSpace(name) || name.Length > 32)
            return false;

        // Check if name already exists
        if (_groups.Values.Any(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            return false;

        var groupId = GetNextGroupId();
        if (groupId == 0) // No available ID
            return false;

        var group = new VipGroup(groupId, name, iconId);
        _groups[groupId] = group;

        OnGroupCreated?.Invoke(_player, group);
        return true;
    }

    public bool RemoveGroup(byte groupId)
    {
        if (groupId == DefaultGroupId || !_groups.ContainsKey(groupId))
            return false;

        var group = _groups[groupId];
        
        // Move all members to default group
        foreach (var memberId in group.Members.ToList())
        {
            MovePlayerToGroup(memberId, DefaultGroupId);
        }

        _groups.Remove(groupId);
        OnGroupRemoved?.Invoke(_player, groupId);
        return true;
    }

    public bool EditGroup(byte groupId, string newName, byte newIconId)
    {
        if (!_groups.TryGetValue(groupId, out var group))
            return false;

        if (string.IsNullOrWhiteSpace(newName) || newName.Length > 32)
            return false;

        group.Name = newName;
        group.IconId = newIconId;

        OnGroupEdited?.Invoke(_player, group);
        return true;
    }

    public bool MovePlayerToGroup(uint playerId, byte groupId)
    {
        if (!_vips.TryGetValue(playerId, out var vip))
            return false;

        if (!_groups.ContainsKey(groupId))
            return false;

        var oldGroupId = vip.GroupId;
        if (oldGroupId == groupId)
            return true; // Already in target group

        var newGroup = _groups[groupId];
        if (newGroup.Members.Count >= MaxVipsPerGroup)
            return false;

        // Remove from old group
        if (_groups.TryGetValue(oldGroupId, out var oldGroup))
        {
            oldGroup.RemoveMember(playerId);
        }

        // Add to new group
        vip.GroupId = groupId;
        newGroup.AddMember(playerId);
        
        // Update VIP status
        if (_vipStatuses.TryGetValue(playerId, out var vipStatus))
        {
            vipStatus.GroupId = groupId;
            OnVipStatusChanged?.Invoke(_player, vipStatus);
        }

        OnPlayerMovedToGroup?.Invoke(_player, playerId, oldGroupId, groupId);
        return true;
    }

    public IVipGroup GetPlayerGroup(uint playerId)
    {
        if (!_vips.TryGetValue(playerId, out var vip))
            return null;

        return _groups.TryGetValue(vip.GroupId, out var group) ? group : null;
    }

    public IVipGroup GetGroup(byte groupId)
    {
        return _groups.TryGetValue(groupId, out var group) ? group : null;
    }

    public IEnumerable<IVipGroup> GetAllGroups()
    {
        return _groups.Values.OrderBy(g => g.GroupId);
    }

    public byte GetNextGroupId()
    {
        for (byte i = 1; i < MaxGroups; i++)
        {
            if (!_groups.ContainsKey(i))
                return i;
        }
        return 0;
    }

    #endregion

    #region VIP Status Management

    public IVipStatus GetVipStatus(uint playerId)
    {
        return _vipStatuses.TryGetValue(playerId, out var status) ? status : null;
    }

    public void UpdateVipStatus(uint playerId, bool isOnline)
    {
        if (!_vipStatuses.TryGetValue(playerId, out var vipStatus))
            return;

        var oldOnlineStatus = vipStatus.IsOnline;
        vipStatus.IsOnline = isOnline;
        
        if (isOnline)
        {
            vipStatus.LastSeen = DateTime.UtcNow;
        }

        // Trigger notification if configured
        if (oldOnlineStatus != isOnline && _configuration.NotifyOnLogin)
        {
            var group = GetGroup(vipStatus.GroupId);
            if (group?.NotificationSettings?.NotifyOnLogin == true)
            {
                // TODO: Send notification to player
            }
        }

        OnVipStatusChanged?.Invoke(_player, vipStatus);
    }

    public void UpdateVipInfo(uint playerId, ushort? level, string vocation)
    {
        if (!_vipStatuses.TryGetValue(playerId, out var vipStatus))
            return;

        if (level.HasValue)
            vipStatus.Level = level.Value;
            
        if (!string.IsNullOrEmpty(vocation))
            vipStatus.Vocation = vocation;

        OnVipStatusChanged?.Invoke(_player, vipStatus);
    }

    public bool SetVipDescription(uint playerId, string description)
    {
        if (!_vipStatuses.TryGetValue(playerId, out var vipStatus))
            return false;

        if (description?.Length > 128)
            return false;

        vipStatus.Description = description ?? string.Empty;
        OnVipStatusChanged?.Invoke(_player, vipStatus);
        return true;
    }

    public IEnumerable<IVipStatus> GetOnlineVipsInGroup(byte groupId)
    {
        return _vipStatuses.Values
            .Where(v => v.GroupId == groupId && v.IsOnline)
            .OrderBy(v => v.Name);
    }

    public IEnumerable<IVipStatus> GetSortedVips()
    {
        var vips = _vipStatuses.Values.AsEnumerable();

        // Sort by configuration preference
        if (_configuration.SortByStatus)
        {
            vips = vips.OrderByDescending(v => v.IsOnline)
                      .ThenBy(v => v.Name);
        }
        else if (_configuration.SortByGroup)
        {
            vips = vips.OrderBy(v => v.GroupId)
                      .ThenBy(v => v.Name);
        }
        else
        {
            vips = vips.OrderBy(v => v.Name);
        }

        return vips;
    }

    #endregion

    #region Data Loading

    /// <summary>
    /// Loads VIP groups from database entities (called during player login)
    /// </summary>
    public void LoadVipGroups(IEnumerable<(byte GroupId, string GroupName, byte IconId, bool Customizable)> groupsData)
    {
        foreach (var (groupId, groupName, iconId, customizable) in groupsData)
        {
            // Load all groups from database, including any that might have ID 1
            var group = new VipGroup(groupId, groupName, iconId, customizable);
            _groups[groupId] = group;
        }
    }

    /// <summary>
    /// Loads VIP group members from database entities
    /// </summary>
    public void LoadVipGroupMembers(IEnumerable<(byte GroupId, uint VipPlayerId)> membersData)
    {
        foreach (var (groupId, vipPlayerId) in membersData)
        {
            if (_groups.TryGetValue(groupId, out var group))
            {
                group.AddMember(vipPlayerId);
            }
        }
    }

    #endregion

    #region Configuration Management

    public bool UpdateConfiguration(IVipConfiguration configuration)
    {
        if (configuration == null)
            return false;

        _configuration = configuration;
        OnConfigurationChanged?.Invoke(_player, configuration);
        return true;
    }

    #endregion
}
