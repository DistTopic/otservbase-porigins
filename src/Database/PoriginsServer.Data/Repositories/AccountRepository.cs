using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PoriginsServer.Data.Contexts;
using PoriginsServer.Data.Entities;
using PoriginsServer.Data.Interfaces;
using Serilog;

namespace PoriginsServer.Data.Repositories;

public class AccountRepository : BaseRepository<AccountEntity>, IAccountRepository
{
    #region constructors

    public AccountRepository(DbContextOptions<NeoContext> contextOptions, ILogger logger) : base(contextOptions,
        logger)
    {
    }

    #endregion

    #region public methods implementation

    #region gets

    public async Task<AccountEntity> GetAccount(string name, string password)
    {
        await using var context = NewDbContext;

        return await context.Accounts
            .Where(x => (x.EmailAddress.Equals(name) || x.AccountName.Equals(name)) && x.Password.Equals(password))
            .Include(x => x.Players)
            .ThenInclude(x => x.World)
            .SingleOrDefaultAsync();
    }

    public async Task<PlayerEntity> GetPlayer(string accountName, string password, string charName,
        bool includeDeathList = false, bool includeKillsLastMonth = false)
    {
        await using var context = NewDbContext;

        var query = context.Players.Where(x => x.Account.EmailAddress.Equals(accountName) &&
                                               x.Account.Password.Equals(password) &&
                                               x.Name.Equals(charName))
            .Include(x => x.PlayerItems)
            .Include(x => x.PlayerInventoryItems)
            .Include(x => x.World)
            .Include(x => x.Account)
            .ThenInclude(x => x.VipList)
            .ThenInclude(x => x.Player)
            .Include(x => x.GuildMember)
            .ThenInclude(x => x.Guild)
            .Include(x => x.GuildMember)
            .ThenInclude(x => x.Rank)
            .Include(x => x.PlayerStorages);

        if (includeDeathList)
            query.Include(x => x.Deaths)
                .ThenInclude(x => x.Killers);

        var result = await query.AsNoTracking().SingleOrDefaultAsync();

        if (result is null) return null;

        if (includeKillsLastMonth)
        {
            var lastMonth = DateTime.Now.AddMonths(-1).ToUniversalTime();
            result.KillsLastMonth = await context.PlayerDeathKillers
                .Include(x => x.PlayerDeath)
                .Where(x => x.PlayerId == result.Id && x.PlayerDeath.DeathDateTime >= lastMonth)
                .Select(x => x.PlayerDeath)
                .AsNoTracking()
                .ToListAsync();
        }

        return result;
    }

    public async Task<PlayerEntity> GetOnlinePlayer(string accountName)
    {
        await using var context = NewDbContext;

        return await context.Players
            .Include(x => x.Account)
            .Where(x => x.Account.EmailAddress.Equals(accountName) && x.Online)
            .FirstOrDefaultAsync();
    }


    #endregion

    #region inserts

    public async Task AddPlayerToVipList(int accountId, int playerId)
    {
        await using var context = NewDbContext;

        await context.AccountsVipList.AddAsync(new AccountVipListEntity
        {
            AccountId = accountId,
            PlayerId = playerId
        });

        await CommitChanges(context);
    }

    #endregion

    #region updates

    public async Task<int> Ban(uint accountId, string reason, uint bannedByAccountId)
    {
        await using var context = NewDbContext;

        return await context.Accounts
            .Where(x => x.Id == accountId)
            .ExecuteUpdateAsync(x
                => x.SetProperty(y => y.BannedBy, bannedByAccountId)
                    .SetProperty(y => y.BanishmentReason, reason)
                    .SetProperty(y => y.BanishedAt, DateTime.Now));
    }

    #endregion

    #region deletes

    public async Task RemoveFromVipList(int accountId, int playerId)
    {
        
        await using var context = NewDbContext;

        // Remove from AccountsVipList (traditional VIP table)
        var vipItem = await context.AccountsVipList.SingleOrDefaultAsync(x =>
            x.PlayerId == playerId && x.AccountId == accountId);

        if (vipItem != null)
        {
            context.AccountsVipList.Remove(vipItem);
        }
        else
        {
        }

        // Remove from AccountVipGroupMembers (VIP groups table)
        var groupMembers = await context.AccountVipGroupMembers
            .Where(x => x.AccountId == accountId && x.VipPlayerId == playerId)
            .ToListAsync();

        if (groupMembers.Any())
        {
            foreach (var member in groupMembers)
            {
            }
            context.AccountVipGroupMembers.RemoveRange(groupMembers);
        }
        else
        {
        }

        try 
        {
            await CommitChanges(context);
        }
        catch (Exception ex)
        {
            throw;
        }
        
    }

    public async Task UpdateVipDescription(int accountId, int playerId, string description)
    {
        await using var context = NewDbContext;

        var vipEntry = await context.AccountsVipList.SingleOrDefaultAsync(x =>
            x.PlayerId == playerId && x.AccountId == accountId);

        if (vipEntry is null) return;

        vipEntry.Description = description ?? string.Empty;
        await CommitChanges(context);
    }

    public async Task UpdateVipGroup(int accountId, int vipPlayerId, byte newGroupId)
    {
        
        await using var context = NewDbContext;

        // Update in AccountsVipList (traditional VIP table)
        var vipEntry = await context.AccountsVipList.SingleOrDefaultAsync(x =>
            x.PlayerId == vipPlayerId && x.AccountId == accountId);

        if (vipEntry != null)
        {
            vipEntry.GroupId = newGroupId;
        }
        else
        {
            return;
        }

        // Handle AccountVipGroupMembers table
        // Remove from any existing group
        var existingGroupMember = await context.AccountVipGroupMembers
            .SingleOrDefaultAsync(x => x.AccountId == accountId && x.VipPlayerId == vipPlayerId);

        if (existingGroupMember != null)
        {
            existingGroupMember.GroupId = newGroupId;
        }
        else if (newGroupId != 1) // Only add to AccountVipGroupMembers if not "No Group" (ID 1)
        {
            var newGroupMember = new AccountVipGroupMemberEntity
            {
                AccountId = accountId,
                VipPlayerId = vipPlayerId,
                GroupId = newGroupId,
                AddedAt = DateTime.UtcNow
            };
            context.AccountVipGroupMembers.Add(newGroupMember);
        }

        try
        {
            await CommitChanges(context);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    #endregion

    #endregion
}