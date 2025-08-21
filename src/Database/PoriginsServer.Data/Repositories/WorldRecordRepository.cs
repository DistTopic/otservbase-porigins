using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PoriginsServer.Data.Contexts;
using PoriginsServer.Data.Entities;
using PoriginsServer.Data.Interfaces;
using Serilog;

namespace PoriginsServer.Data.Repositories;

public class WorldRecordRepository : BaseRepository<WorldRecordEntity>, IWorldRecordRepository
{
    #region constructors

    public WorldRecordRepository(DbContextOptions<NeoContext> contextOptions, ILogger logger) : base(contextOptions,
        logger)
    {
    }

    #endregion

    public async Task<WorldRecordEntity> GetLastFromWord(int worldId)
    {
        await using var context = NewDbContext;
        return await context.WorldRecords
            .OrderBy(c => c.CreatedAt)
            .LastOrDefaultAsync(c => c.WorldId == worldId);
    }
}