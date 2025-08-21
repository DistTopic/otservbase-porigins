using Microsoft.EntityFrameworkCore;
using PoriginsServer.Data.Contexts;
using PoriginsServer.Data.Entities;
using PoriginsServer.Data.Interfaces;
using Serilog;

namespace PoriginsServer.Data.Repositories;

public class AccountPremiumHistoryRepository(DbContextOptions<NeoContext> contextOptions, ILogger logger)
    : BaseRepository<AccountPremiumHistoryEntity>(contextOptions,
        logger), IAccountPremiumHistoryRepository;