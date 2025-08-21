using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PoriginsServer.Data.Entities;

namespace PoriginsServer.Data.Interfaces;

public interface IVipGroupRepository
{
    Task<IEnumerable<AccountVipGroupEntity>> GetVipGroupsByAccountIdAsync(int accountId);
    Task<IEnumerable<(byte GroupId, int VipPlayerId)>> GetVipListWithGroupsByAccountIdAsync(int accountId);
    Task<IEnumerable<(byte GroupId, int VipPlayerId, string PlayerName)>> GetVipListWithGroupsAndNamesAsync(int accountId);
    Task<AccountVipGroupEntity> CreateVipGroupAsync(int accountId, byte groupId, string groupName, byte iconId = 0, bool customizable = true);
    Task<bool> UpdateVipGroupAsync(int accountId, byte groupId, string newGroupName, byte newIconId);
    Task<bool> RemoveVipGroupAsync(int accountId, byte groupId);
    Task<bool> AddPlayerToVipGroupAsync(int accountId, byte groupId, int vipPlayerId);
    Task<bool> RemovePlayerFromVipGroupAsync(int accountId, byte groupId, int vipPlayerId);
    Task<bool> MovePlayerToVipGroupAsync(int accountId, int vipPlayerId, byte fromGroupId, byte toGroupId);
    Task<byte> GetNextAvailableGroupIdAsync(int accountId);
    Task<bool> VipGroupExistsAsync(int accountId, byte groupId);
    Task<bool> VipGroupNameExistsAsync(int accountId, string groupName);
    Task<AccountVipGroupEntity> EnsureNoGroupExistsAsync(int accountId);
}
