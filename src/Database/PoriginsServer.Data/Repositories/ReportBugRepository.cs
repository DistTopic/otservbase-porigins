using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PoriginsServer.Data.Contexts;
using PoriginsServer.Data.Entities;
using PoriginsServer.Data.Interfaces;
using Serilog;

namespace PoriginsServer.Data.Repositories;

public class ReportBugRepository : BaseRepository<ReportBugEntity>, IReportBugRepository
{
    public ReportBugRepository(DbContextOptions<NeoContext> contextOptions, ILogger logger) : base(contextOptions,
        logger)
    {
    }

    public async Task<ReportBugEntity> GetLatestReportPendingByPlayerIdAsync(uint playerId)
    {
        await using var context = NewDbContext;
        return await context.ReportBugs
            .Where(x => x.PlayerId == playerId && x.ClosedAt == null)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync();
    }
}