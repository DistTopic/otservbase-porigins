using System.Threading.Tasks;
using PoriginsServer.Data.Entities;

namespace PoriginsServer.Data.Interfaces;

public interface IReportBugRepository : IBaseRepositoryNeo<ReportBugEntity>
{
    Task<ReportBugEntity> GetLatestReportPendingByPlayerIdAsync(uint playerId);
}