using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PoriginsServer.Data.Contexts;
using PoriginsServer.Data.Entities;
using PoriginsServer.Data.Interfaces;
using Serilog;

namespace PoriginsServer.Data.Repositories;

public class WorldRepository : BaseRepository<WorldEntity>, IWorldRepository
{
    public WorldRepository(DbContextOptions<NeoContext> contextOptions, ILogger logger) : base(contextOptions,
        logger)
    {
    }
}