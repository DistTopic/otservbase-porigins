using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PoriginsServer.Data.Contexts;
using PoriginsServer.Data.Entities;
using PoriginsServer.Data.Interfaces;

namespace PoriginsServer.Data.Repositories;

public class VipGroupRepository : IVipGroupRepository
{
    private readonly NeoContext _context;

    public VipGroupRepository(NeoContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AccountVipGroupEntity>> GetVipGroupsByAccountIdAsync(int accountId)
    {
        return await _context.AccountVipGroups
            .Where(g => g.AccountId == accountId)
            .OrderBy(g => g.GroupId)
            .ToListAsync();
    }

    public async Task<IEnumerable<(byte GroupId, int VipPlayerId)>> GetVipListWithGroupsByAccountIdAsync(int accountId)
    {
        return await _context.AccountsVipList
            .Where(v => v.AccountId == accountId)
            .Select(v => new ValueTuple<byte, int>((byte)v.GroupId, v.PlayerId))
            .ToListAsync();
    }

    public async Task<IEnumerable<(byte GroupId, int VipPlayerId, string PlayerName)>> GetVipListWithGroupsAndNamesAsync(int accountId)
    {
        return await _context.AccountsVipList
            .Where(v => v.AccountId == accountId)
            .Include(v => v.Player)
            .Select(v => new ValueTuple<byte, int, string>((byte)v.GroupId, v.PlayerId, v.Player.Name))
            .ToListAsync();
    }

    public async Task<AccountVipGroupEntity> CreateVipGroupAsync(int accountId, byte groupId, string groupName, byte iconId = 0, bool customizable = true)
    {
        var vipGroup = new AccountVipGroupEntity
        {
            AccountId = accountId,
            GroupId = groupId,
            GroupName = groupName,
            IconId = iconId,
            Customizable = customizable,
            CreatedAt = DateTime.UtcNow
        };

        _context.AccountVipGroups.Add(vipGroup);
        await _context.SaveChangesAsync();
        return vipGroup;
    }

    public async Task<bool> UpdateVipGroupAsync(int accountId, byte groupId, string newGroupName, byte newIconId)
    {
        var vipGroup = await _context.AccountVipGroups
            .FirstOrDefaultAsync(g => g.AccountId == accountId && g.GroupId == groupId);

        if (vipGroup == null) return false;

        vipGroup.GroupName = newGroupName;
        vipGroup.IconId = newIconId;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveVipGroupAsync(int accountId, byte groupId)
    {
        // First, move all VIPs from this group to group 1 (No Group - default group)
        var vipsInGroup = await _context.AccountsVipList
            .Where(v => v.AccountId == accountId && v.GroupId == groupId)
            .ToListAsync();

        foreach (var vip in vipsInGroup)
        {
            vip.GroupId = 1; // Move to "No Group" default group
        }

        // Remove the group
        var vipGroup = await _context.AccountVipGroups
            .FirstOrDefaultAsync(g => g.AccountId == accountId && g.GroupId == groupId);

        if (vipGroup == null) return false;

        _context.AccountVipGroups.Remove(vipGroup);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AddPlayerToVipGroupAsync(int accountId, byte groupId, int vipPlayerId)
    {
        // Check if player is already in this group
        var existingMember = await _context.AccountVipGroupMembers
            .FirstOrDefaultAsync(m => m.AccountId == accountId && m.VipPlayerId == vipPlayerId && m.GroupId == groupId);

        if (existingMember != null) return false;

        var member = new AccountVipGroupMemberEntity
        {
            AccountId = accountId,
            GroupId = groupId,
            VipPlayerId = vipPlayerId,
            AddedAt = DateTime.UtcNow
        };

        _context.AccountVipGroupMembers.Add(member);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemovePlayerFromVipGroupAsync(int accountId, byte groupId, int vipPlayerId)
    {
        var member = await _context.AccountVipGroupMembers
            .FirstOrDefaultAsync(m => m.AccountId == accountId && m.GroupId == groupId && m.VipPlayerId == vipPlayerId);

        if (member == null) return false;

        _context.AccountVipGroupMembers.Remove(member);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MovePlayerToVipGroupAsync(int accountId, int vipPlayerId, byte fromGroupId, byte toGroupId)
    {
        var member = await _context.AccountVipGroupMembers
            .FirstOrDefaultAsync(m => m.AccountId == accountId && m.VipPlayerId == vipPlayerId && m.GroupId == fromGroupId);

        if (member == null) return false;

        member.GroupId = toGroupId;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<byte> GetNextAvailableGroupIdAsync(int accountId)
    {
        var existingGroups = await _context.AccountVipGroups
            .Where(g => g.AccountId == accountId)
            .Select(g => g.GroupId)
            .ToListAsync();

        // Start from 2 (1 is reserved for "No Group" default group)
        for (byte i = 2; i <= 20; i++)
        {
            if (!existingGroups.Contains(i))
                return i;
        }

        return 0; // No available ID
    }

    public async Task<bool> VipGroupExistsAsync(int accountId, byte groupId)
    {
        return await _context.AccountVipGroups
            .AnyAsync(g => g.AccountId == accountId && g.GroupId == groupId);
    }

    public async Task<bool> VipGroupNameExistsAsync(int accountId, string groupName)
    {
        return await _context.AccountVipGroups
            .AnyAsync(g => g.AccountId == accountId && g.GroupName == groupName);
    }

    public async Task<AccountVipGroupEntity> EnsureNoGroupExistsAsync(int accountId)
    {
        // Check if "No Group" (ID 1) already exists
        var noGroup = await _context.AccountVipGroups
            .FirstOrDefaultAsync(g => g.AccountId == accountId && g.GroupId == 1);

        if (noGroup == null)
        {
            // Create the "No Group" default group
            noGroup = new AccountVipGroupEntity
            {
                AccountId = accountId,
                GroupId = 1,
                GroupName = "No Group",
                IconId = 0,
                Customizable = false, // Cannot be edited or deleted
                CreatedAt = DateTime.UtcNow
            };

            _context.AccountVipGroups.Add(noGroup);
            await _context.SaveChangesAsync();
        }

        return noGroup;
    }
}
