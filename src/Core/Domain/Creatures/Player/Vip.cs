using System.Linq;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Creatures.Players;
using Domain.Common.Helpers;
using Domain.Common.Services;
using Domain.Common.Texts;
using Serilog;

namespace Domain.Creatures.Player;

/// <summary>
/// Enhanced VIP system with group support
/// </summary>
public class VipGroupSystemImpl : IVipGroupSystem
{
    private readonly IPlayer _owner;
    private readonly ILogger _logger;
    private byte _nextGroupId = 1;
    private readonly Dictionary<uint, IVipStatus> _vipStatuses = new();
    private IVipConfiguration _configuration;

    public VipGroupSystemImpl(IPlayer owner, ILogger logger = null)
    {
        _owner = owner;
        _logger = logger ?? Log.Logger;
        Groups = new Dictionary<byte, IVipGroup>();
        VipList = new HashSet<uint>();
        _configuration = new VipConfiguration();
        
        // Initialize default group (ID 0)
        var defaultGroup = new VipGroup(DefaultGroupId, "Default", 0, false);
        Groups[DefaultGroupId] = defaultGroup;
    }

    public Dictionary<byte, IVipGroup> Groups { get; }
    
    public HashSet<uint> VipList { get; set; }
    
    public Dictionary<uint, IVipStatus> VipStatuses => _vipStatuses;
    
    public IVipConfiguration Configuration => _configuration;
    
    public byte DefaultGroupId => 0;
    
    public byte MaxGroups => 20; // Configurable limit
    
    public ushort MaxVipsPerGroup => 200; // Configurable limit

    public bool CreateGroup(string name, byte iconId = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            OperationFailService.Send(_owner.CreatureId, "Group name cannot be empty.");
            return false;
        }

        if (name.Length > 12)
        {
            OperationFailService.Send(_owner.CreatureId, "Group name is too long.");
            return false;
        }

        if (Groups.Count >= MaxGroups)
        {
            OperationFailService.Send(_owner.CreatureId, "You cannot create more groups.");
            return false;
        }

        // Check for duplicate names
        if (Groups.Values.Any(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            OperationFailService.Send(_owner.CreatureId, "A group with this name already exists.");
            return false;
        }

        var groupId = GetNextGroupId();
        var group = new VipGroup(groupId, name, iconId, true);
        Groups[groupId] = group;
        
        OnGroupCreated?.Invoke(_owner, group);
        _logger?.Debug("VIP Group created: Player {PlayerId} created group {GroupId} '{GroupName}'", 
            _owner.Id, groupId, name);
        
        return true;
    }

    public bool RemoveGroup(byte groupId)
    {
        if (groupId == DefaultGroupId)
        {
            OperationFailService.Send(_owner.CreatureId, "Cannot remove the default group.");
            return false;
        }

        if (!Groups.TryGetValue(groupId, out var group))
        {
            OperationFailService.Send(_owner.CreatureId, "Group not found.");
            return false;
        }

        // Move all members to default group
        var defaultGroup = Groups[DefaultGroupId];
        foreach (var memberId in group.Members.ToList())
        {
            group.RemoveMember(memberId);
            defaultGroup.AddMember(memberId);
        }

        Groups.Remove(groupId);
        OnGroupRemoved?.Invoke(_owner, groupId);
        
        _logger?.Debug("VIP Group removed: Player {PlayerId} removed group {GroupId} '{GroupName}', moved {MemberCount} members to default", 
            _owner.Id, groupId, group.Name, group.MemberCount);
        
        return true;
    }

    public bool EditGroup(byte groupId, string newName, byte newIconId)
    {
        if (groupId == DefaultGroupId)
        {
            OperationFailService.Send(_owner.CreatureId, "Cannot edit the default group.");
            return false;
        }

        if (!Groups.TryGetValue(groupId, out var group))
        {
            OperationFailService.Send(_owner.CreatureId, "Group not found.");
            return false;
        }

        if (!group.IsCustomizable)
        {
            OperationFailService.Send(_owner.CreatureId, "This group cannot be edited.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(newName))
        {
            OperationFailService.Send(_owner.CreatureId, "Group name cannot be empty.");
            return false;
        }

        if (newName.Length > 12)
        {
            OperationFailService.Send(_owner.CreatureId, "Group name is too long.");
            return false;
        }

        // Check for duplicate names (excluding current group)
        if (Groups.Values.Any(g => g.Id != groupId && g.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
        {
            OperationFailService.Send(_owner.CreatureId, "A group with this name already exists.");
            return false;
        }

        var oldName = group.Name;
        group.Name = newName;
        group.IconId = newIconId;
        
        OnGroupEdited?.Invoke(_owner, group);
        _logger?.Debug("VIP Group edited: Player {PlayerId} edited group {GroupId} from '{OldName}' to '{NewName}'", 
            _owner.Id, groupId, oldName, newName);
        
        return true;
    }

    public bool MovePlayerToGroup(uint playerId, byte groupId)
    {
        if (!VipList.Contains(playerId))
        {
            OperationFailService.Send(_owner.CreatureId, "Player is not in your VIP list.");
            return false;
        }

        if (!Groups.TryGetValue(groupId, out var targetGroup))
        {
            OperationFailService.Send(_owner.CreatureId, "Target group not found.");
            return false;
        }

        // Find current group
        var currentGroup = GetPlayerGroup(playerId);
        if (currentGroup?.Id == groupId)
        {
            OperationFailService.Send(_owner.CreatureId, "Player is already in this group.");
            return false;
        }

        // Check group capacity
        if (targetGroup.MemberCount >= MaxVipsPerGroup)
        {
            OperationFailService.Send(_owner.CreatureId, "Target group is full.");
            return false;
        }

        // Move player
        var fromGroupId = currentGroup?.Id ?? DefaultGroupId;
        currentGroup?.RemoveMember(playerId);
        targetGroup.AddMember(playerId);
        
        // Update VIP status
        if (_vipStatuses.TryGetValue(playerId, out var vipStatus))
        {
            vipStatus.GroupId = groupId;
            OnVipStatusChanged?.Invoke(_owner, vipStatus);
        }
        
        OnPlayerMovedToGroup?.Invoke(_owner, playerId, fromGroupId, groupId);
        _logger?.Debug("VIP Player moved: Player {PlayerId} moved VIP {VipId} from group {FromGroupId} to {ToGroupId}", 
            _owner.Id, playerId, fromGroupId, groupId);
        
        return true;
    }

    public IVipGroup GetPlayerGroup(uint playerId)
    {
        return Groups.Values.FirstOrDefault(group => group.HasMember(playerId));
    }

    public IVipGroup GetGroup(byte groupId)
    {
        Groups.TryGetValue(groupId, out var group);
        return group;
    }

    public IEnumerable<IVipGroup> GetAllGroups()
    {
        return Groups.Values.OrderBy(g => g.Id);
    }

    public byte GetNextGroupId()
    {
        while (Groups.ContainsKey(_nextGroupId) && _nextGroupId < byte.MaxValue)
        {
            _nextGroupId++;
        }
        return _nextGroupId++;
    }

    #region Original IVip Implementation
    
    public void LoadVipList(IEnumerable<(uint, string)> vips)
    {
        if (Guard.AnyNull(vips)) return;
        
        var vipList = new HashSet<(uint, string)>();
        var defaultGroup = Groups[DefaultGroupId];
        
        foreach (var vip in vips)
        {
            if (string.IsNullOrWhiteSpace(vip.Item2)) continue;

            var vipId = vip.Item1;
            var vipName = vip.Item2;
            
            VipList.Add(vipId);
            defaultGroup.AddMember(vipId);
            
            // Create VIP status for each loaded VIP (this was missing!)
            var vipStatus = new VipStatus(vipId, vipName, DefaultGroupId);
            _vipStatuses[vipId] = vipStatus;
            
            vipList.Add(vip);
        }

        OnLoadedVipList?.Invoke(_owner, vipList);
        _logger?.Debug("VIP List loaded: Player {PlayerId} loaded {VipCount} VIPs with statuses", _owner.Id, vipList.Count);
        
        // Validate VIP system consistency after loading
        ValidateVipSystemConsistency();
    }

    /// <summary>
    /// Validates and fixes VIP system consistency issues
    /// </summary>
    private void ValidateVipSystemConsistency()
    {
        var inconsistenciesFound = 0;
        
        // Check for VIPs in VipList that don't have VipStatus
        foreach (var vipId in VipList.ToList())
        {
            if (!_vipStatuses.ContainsKey(vipId))
            {
                _logger.Warning("VIP consistency issue: Player {PlayerId} has VIP {VipId} in VipList but no VipStatus", 
                    _owner.Id, vipId);
                
                // Try to find the VIP in any group to get the name
                string vipName = "Unknown";
                foreach (var group in Groups.Values)
                {
                    if (group.HasMember(vipId))
                    {
                        // We'll need to query the database for the name if needed
                        break;
                    }
                }
                
                // Create missing VipStatus
                var vipStatus = new VipStatus(vipId, vipName, DefaultGroupId);
                _vipStatuses[vipId] = vipStatus;
                inconsistenciesFound++;
            }
        }
        
        // Check for VipStatus that don't exist in VipList
        foreach (var statusEntry in _vipStatuses.ToList())
        {
            if (!VipList.Contains(statusEntry.Key))
            {
                _logger.Warning("VIP consistency issue: Player {PlayerId} has VipStatus for {VipId} but not in VipList", 
                    _owner.Id, statusEntry.Key);
                
                // Add to VipList and ensure it's in default group
                VipList.Add(statusEntry.Key);
                var defaultGroup = Groups[DefaultGroupId];
                if (!defaultGroup.HasMember(statusEntry.Key))
                {
                    defaultGroup.AddMember(statusEntry.Key);
                }
                inconsistenciesFound++;
            }
        }
        
        if (inconsistenciesFound > 0)
        {
            _logger.Information("VIP consistency validation completed: Player {PlayerId} had {InconsistencyCount} inconsistencies fixed", 
                _owner.Id, inconsistenciesFound);
        }
    }

    public bool AddToVip(IPlayer player)
    {
        return AddToVip(player, DefaultGroupId);
    }

    public bool AddToVip(uint playerId, string playerName)
    {
        if (string.IsNullOrWhiteSpace(playerName)) return false;

        VipList ??= new HashSet<uint>();

        if (VipList.Count >= 200)
        {
            OperationFailService.Send(_owner.CreatureId, "You cannot add more buddies.");
            return false;
        }

        if (!VipList.Add(playerId))
        {
            // Player already in VIP list - just update status
            if (_vipStatuses.TryGetValue(playerId, out var existingStatus))
            {
                // Update name if different
                if (existingStatus.PlayerName != playerName)
                {
                    var updatedStatus = new VipStatus(playerId, playerName, existingStatus.GroupId);
                    updatedStatus.Level = existingStatus.Level;
                    updatedStatus.Vocation = existingStatus.Vocation;
                    updatedStatus.IsOnline = existingStatus.IsOnline;
                    _vipStatuses[playerId] = updatedStatus;
                }
            }
            return true; // Already exists, but that's okay for loading
        }

        // Add to default group
        var group = Groups[DefaultGroupId];
        group.AddMember(playerId);
        
        // Create initial VIP status
        var vipStatus = new VipStatus(playerId, playerName, DefaultGroupId);
        _vipStatuses[playerId] = vipStatus;

        _logger?.Debug("VIP added via loading: Player {PlayerId} added {VipPlayerId} '{VipPlayerName}' to group {GroupId}", 
            _owner.Id, playerId, playerName, DefaultGroupId);

        OnAddedToVipList?.Invoke(_owner, playerId, playerName);
        return true;
    }

    public bool AddToVip(IPlayer player, byte groupId)
    {
        if (Guard.AnyNull(player)) return false;
        if (string.IsNullOrWhiteSpace(player.Name)) return false;

        VipList ??= new HashSet<uint>();

        if (VipList.Count >= 200)
        {
            OperationFailService.Send(_owner.CreatureId, "You cannot add more buddies.");
            return false;
        }

        if (player.Group.FlagIsEnabled(PlayerFlag.SpecialVip))
            if (!_owner.Group.FlagIsEnabled(PlayerFlag.SpecialVip))
            {
                OperationFailService.Send(_owner.CreatureId, TextConstants.CANNOT_ADD_PLAYER_TO_VIP_LIST);
                return false;
            }

        if (!VipList.Add(player.Id))
        {
            OperationFailService.Send(_owner.CreatureId, "This player is already in your list.");
            return false;
        }

        // Add to specified group or default
        if (!Groups.TryGetValue(groupId, out var group))
        {
            group = Groups[DefaultGroupId];
        }

        if (group.MemberCount >= MaxVipsPerGroup)
        {
            VipList.Remove(player.Id); // Rollback
            OperationFailService.Send(_owner.CreatureId, "Target group is full.");
            return false;
        }

        group.AddMember(player.Id);
        
        // Create initial VIP status
        var vipStatus = new VipStatus(player.Id, player.Name, groupId);
        _vipStatuses[player.Id] = vipStatus;
        
        OnAddedToVipList?.Invoke(_owner, player.Id, player.Name);
        OnVipStatusChanged?.Invoke(_owner, vipStatus);
        
        _logger?.Debug("VIP Added: Player {PlayerId} added {VipName} ({VipId}) to group {GroupId}", 
            _owner.Id, player.Name, player.Id, groupId);
        
        return true;
    }

    public bool RemoveFromVip(uint playerId)
    {
        if (VipList?.Remove(playerId) == true)
        {
            // Remove from all groups
            foreach (var group in Groups.Values)
            {
                group.RemoveMember(playerId);
            }
            
            // Remove VIP status
            _vipStatuses.Remove(playerId);
            
            _logger?.Debug("VIP Removed: Player {PlayerId} removed VIP {VipId}", _owner.Id, playerId);
            
            // Trigger removal event for client notification
            OnRemovedFromVipList?.Invoke(_owner, playerId);
            
            return true;
        }
        return false;
    }

    public bool HasInVipList(uint playerId)
    {
        return VipList.Contains(playerId);
    }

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

        OnVipStatusChanged?.Invoke(_owner, vipStatus);
    }

    public void UpdateVipInfo(uint playerId, ushort? level, string vocation)
    {
        if (!_vipStatuses.TryGetValue(playerId, out var vipStatus))
            return;

        if (level.HasValue)
            vipStatus.Level = level;
            
        if (!string.IsNullOrEmpty(vocation))
            vipStatus.Vocation = vocation;

        OnVipStatusChanged?.Invoke(_owner, vipStatus);
    }

    public bool SetVipDescription(uint playerId, string description)
    {
        if (!_vipStatuses.TryGetValue(playerId, out var vipStatus))
            return false;

        if (description?.Length > 128)
            return false;

        vipStatus.Description = description ?? string.Empty;
        OnVipStatusChanged?.Invoke(_owner, vipStatus);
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

    #region Configuration Management

    public bool UpdateConfiguration(IVipConfiguration configuration)
    {
        if (configuration == null)
            return false;

        _configuration = configuration;
        OnConfigurationChanged?.Invoke(_owner, configuration);
        return true;
    }

    #endregion

    #region Data Loading Methods
    
    /// <summary>
    /// Loads VIP groups from database data
    /// </summary>
    public void LoadVipGroups(IEnumerable<(byte GroupId, string GroupName, byte IconId, bool Customizable)> groups)
    {
        if (groups == null) return;

        // Clear existing groups except default
        var groupsToRemove = Groups.Keys.Where(id => id != DefaultGroupId).ToList();
        foreach (var groupId in groupsToRemove)
        {
            Groups.Remove(groupId);
        }

        // Load groups from database
        foreach (var (groupId, groupName, iconId, customizable) in groups)
        {
            if (groupId == DefaultGroupId) continue; // Skip default, already initialized
            
            var group = new VipGroup(groupId, groupName, iconId, customizable);
            Groups[groupId] = group;
            
            // Update next group ID
            if (groupId >= _nextGroupId)
            {
                _nextGroupId = (byte)(groupId + 1);
            }
        }

        _logger?.Debug("Loaded {GroupCount} VIP groups for player {PlayerId}", Groups.Count - 1, _owner.Id);
    }

    /// <summary>
    /// Loads VIP group members from database data
    /// </summary>
    public void LoadVipGroupMembers(IEnumerable<(byte GroupId, uint VipPlayerId)> members)
    {
        if (members == null) return;

        // Clear all group members
        foreach (var group in Groups.Values)
        {
            group.ClearMembers();
        }

        // Load members into groups
        foreach (var (groupId, vipPlayerId) in members)
        {
            if (Groups.TryGetValue(groupId, out var group))
            {
                group.AddMember(vipPlayerId);
            }
            else
            {
                // Add to default group if target group doesn't exist
                Groups[DefaultGroupId].AddMember(vipPlayerId);
                _logger?.Warning("VIP member {VipId} assigned to non-existent group {GroupId}, moved to default group", 
                    vipPlayerId, groupId);
            }
        }

        _logger?.Debug("Loaded VIP group members for player {PlayerId}", _owner.Id);
    }

    #endregion

    #region Debug and Administrative Methods
    
    /// <summary>
    /// Forces a refresh of the VIP list from current data (for debugging)
    /// </summary>
    public void RefreshVipList()
    {
        _logger?.Information("Manual VIP list refresh requested for player {PlayerId} ({PlayerName})", _owner.Id, _owner.Name);
        
        // Convert current VIP data back to the format expected by LoadVipList
        var currentVips = new List<(uint, string)>();
        
        foreach (var vipStatus in _vipStatuses.Values)
        {
            currentVips.Add((vipStatus.PlayerId, vipStatus.PlayerName));
        }
        
        // Clear current state
        VipList.Clear();
        _vipStatuses.Clear();
        foreach (var group in Groups.Values)
        {
            group.ClearMembers();
        }
        
        // Reload
        LoadVipList(currentVips);
        
        _logger?.Information("VIP list refreshed for player {PlayerId} with {VipCount} entries", _owner.Id, currentVips.Count);
    }
    
    /// <summary>
    /// Gets debug information about the current VIP system state
    /// </summary>
    public string GetVipDebugInfo()
    {
        var info = $"VIP Debug Info for Player {_owner.Id} ({_owner.Name}):\n";
        info += $"- VipList Count: {VipList?.Count ?? 0}\n";
        info += $"- VipStatuses Count: {_vipStatuses.Count}\n";
        info += $"- Groups Count: {Groups.Count}\n";
        
        foreach (var group in Groups.Values)
        {
            info += $"  - Group {group.Id} '{group.Name}': {group.MemberCount} members\n";
        }
        
        info += "VIP Details:\n";
        foreach (var vipStatus in _vipStatuses.Values)
        {
            info += $"  - {vipStatus.PlayerName} (ID: {vipStatus.PlayerId}, Group: {vipStatus.GroupId}, Online: {vipStatus.IsOnline})\n";
        }
        
        return info;
    }
    
    #endregion

    public event AddToVipList OnAddedToVipList;
    public event PlayerLoadVipList OnLoadedVipList;
    public event RemoveFromVipList OnRemovedFromVipList;
    public event VipGroupCreated OnGroupCreated;
    public event VipGroupRemoved OnGroupRemoved;
    public event VipGroupEdited OnGroupEdited;
    public event VipPlayerMovedToGroup OnPlayerMovedToGroup;
    public event VipPlayerStatusChanged OnVipStatusChanged;
    public event VipConfigurationChanged OnConfigurationChanged;
    
    #endregion
}

/// <summary>
/// Backward compatibility wrapper that maintains the original Vip class interface
/// </summary>
public class Vip : VipGroupSystemImpl
{
    public Vip(IPlayer owner) : base(owner)
    {
    }
}