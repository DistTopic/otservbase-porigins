using System.Threading.Tasks;
using PoriginsServer.Data.Entities;

namespace PoriginsServer.Data.Interfaces;

public interface IWorldRecordRepository : IBaseRepositoryNeo<WorldRecordEntity>
{
    Task<WorldRecordEntity> GetLastFromWord(int worldId);
}