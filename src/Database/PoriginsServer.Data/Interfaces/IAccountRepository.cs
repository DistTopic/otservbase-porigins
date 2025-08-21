using System.Threading.Tasks;
using PoriginsServer.Data.Entities;

namespace PoriginsServer.Data.Interfaces;

public interface IAccountRepository : IBaseRepositoryNeo<AccountEntity>
{
    Task<AccountEntity> GetAccount(string name, string password);
    Task AddPlayerToVipList(int accountId, int playerId);
    Task RemoveFromVipList(int accountId, int playerId);
    Task UpdateVipDescription(int accountId, int playerId, string description);
    Task UpdateVipGroup(int accountId, int vipPlayerId, byte newGroupId);

    Task<PlayerEntity> GetPlayer(string accountName, string password, string charName, bool includeDeathList = false,
        bool includeKillsLastMonth = false);

    Task<PlayerEntity> GetOnlinePlayer(string accountName);
    Task<int> Ban(uint accountId, string reason, uint bannedByAccountId);
}