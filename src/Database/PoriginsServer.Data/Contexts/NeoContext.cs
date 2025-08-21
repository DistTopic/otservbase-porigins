using System.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PoriginsServer.Data.Configurations;
using PoriginsServer.Data.Entities;
using PoriginsServer.Data.Extensions;
using PoriginsServer.Data.Helpers;
using Serilog;
using Domain.Entities.Database;
using PoriginsServer.Game.Core.Domain.Entities.Depot;

namespace PoriginsServer.Data.Contexts;

public class NeoContext : DbContext
{
    private readonly ILogger _logger;

    public NeoContext(DbContextOptions<NeoContext> options, ILogger logger)
        : base(options)
    {
        _logger = logger;
    }

    public DbSet<AccountEntity> Accounts { get; set; }
    public DbSet<PlayerEntity> Players { get; set; }
    public DbSet<PlayerItemEntity> PlayerItems { get; set; }
    public DbSet<PlayerDepotItemEntity> PlayerDepotItems { get; set; }
    public DbSet<PlayerInventoryItemEntity> PlayerInventoryItems { get; set; }
    public DbSet<AccountVipListEntity> AccountsVipList { get; set; }
    public DbSet<AccountVipGroupEntity> AccountVipGroups { get; set; }
    public DbSet<AccountVipGroupMemberEntity> AccountVipGroupMembers { get; set; }
    public DbSet<GuildEntity> Guilds { get; set; }
    public DbSet<GuildMembershipEntity> GuildMemberships { get; set; }
    public DbSet<GuildRankEntity> GuildRanks { get; set; }
    public DbSet<GuildWarEntity> GuildWars { get; set; }
    public DbSet<GuildWarKillEntity> GuildWarKills { get; set; }
    public DbSet<GuildInviteEntity> GuildInvites { get; set; }
    public DbSet<WorldEntity> Worlds { get; set; }
    public DbSet<PlayerQuestEntity> PlayerQuests { get; set; }
    public DbSet<PlayerOutfitAddonEntity> PlayerOutfitAddons { get; set; }
    public DbSet<PlayerStorageEntity> PlayerStorages { get; set; }
    public DbSet<WorldRecordEntity> WorldRecords { get; set; }
    public DbSet<PlayerDeathEntity> PlayerDeaths { get; set; }
    public DbSet<PlayerDeathKillerEntity> PlayerDeathKillers { get; set; }

    public DbSet<AccountPremiumHistoryEntity> AccountPremiumHistories { get; set; }

    public DbSet<IpBanEntity> IpBans { get; set; }

    public DbSet<ReportBugEntity> ReportBugs { get; set; }

    public DbSet<HouseEntity> Houses { get; set; }
    public DbSet<HouseListEntity> HouseList { get; set; }

    // Pokemon-related entities
    public DbSet<CapturedPokemonEntity> CapturedPokemons { get; set; }
    public DbSet<PokemonSpeciesEntity> PokemonSpecies { get; set; }
    public DbSet<PokemonAbilityEntity> PokemonAbilities { get; set; }
    public DbSet<PokemonSpeciesAbilityEntity> PokemonSpeciesAbilities { get; set; }

    // Depot system entities
    public DbSet<DepotLocker> DepotLockers { get; set; }
    public DbSet<DepotChest> DepotChests { get; set; }
    public DbSet<DepotItem> DepotItems { get; set; }
    public DbSet<MailBox> MailBoxes { get; set; }
    public DbSet<MailItem> MailItems { get; set; }
    public DbSet<StashItem> StashItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.LogTo(m => _logger.Verbose("{Message}", m),
            (eventId, _) => eventId.Name == $"{DbLoggerCategory.Database.Command.Name}.CommandExecuted");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new AccountEntityConfiguration());
        modelBuilder.ApplyConfiguration(new PlayerInventoryItemEntityConfiguration());
        modelBuilder.ApplyConfiguration(new PlayerItemEntityConfiguration());
        modelBuilder.ApplyConfiguration(new PlayerDepotItemEntitytConfiguration());
        modelBuilder.ApplyConfiguration(new PlayerEntityConfiguration());
        modelBuilder.ApplyConfiguration(new GuildEntityConfiguration());
        modelBuilder.ApplyConfiguration(new GuildRankEntityConfiguration());
        modelBuilder.ApplyConfiguration(new WorldEntityConfiguration());
        modelBuilder.ApplyConfiguration(new AccountPremiumHistoryEntityConfiguration());
        modelBuilder.ApplyConfiguration(new PlayerDeathEntityConfiguration());
        modelBuilder.ApplyConfiguration(new PlayerDeathKillerEntityConfiguration());

        // Pokemon entities configurations
        modelBuilder.ApplyConfiguration(new PokemonSpeciesEntityConfiguration());
        modelBuilder.ApplyConfiguration(new CapturedPokemonEntityConfiguration());
        modelBuilder.ApplyConfiguration(new PokemonAbilityEntityConfiguration());
        modelBuilder.ApplyConfiguration(new PokemonSpeciesAbilityEntityConfiguration());

        // Depot system configurations
        modelBuilder.ApplyConfiguration(new DepotLockerEntityConfiguration());
        modelBuilder.ApplyConfiguration(new MailBoxEntityConfiguration());
        modelBuilder.ApplyConfiguration(new DepotChestEntityConfiguration());
        modelBuilder.ApplyConfiguration(new DepotItemEntityConfiguration());
        modelBuilder.ApplyConfiguration(new MailItemEntityConfiguration());
        modelBuilder.ApplyConfiguration(new StashItemEntityConfiguration());

        modelBuilder.ApplyConfiguration(new PlayerQuestEntityConfiguration());
        modelBuilder.ApplyConfiguration(new PlayerOutfitAddonEntityConfiguration());
        modelBuilder.ApplyConfiguration(new AccountVipListEntityConfiguration());
        modelBuilder.ApplyConfiguration(new GuildMembershipEntityConfiguration());
        modelBuilder.ApplyConfiguration(new GuildWarEntityConfiguration());
        modelBuilder.ApplyConfiguration(new GuildWarKillEntityConfiguration());
        modelBuilder.ApplyConfiguration(new GuildInviteEntityConfiguration());
        modelBuilder.ApplyConfiguration(new PlayerStorageEntityConfiguration());
        modelBuilder.ApplyConfiguration(new IpBanEntityConfiguration());
        modelBuilder.ApplyConfiguration(new ReportBugEntityConfiguration());
        modelBuilder.ApplyConfiguration(new HouseEntityConfiguration());
        modelBuilder.ApplyConfiguration(new HouseListEntityConfiguration());

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            // Skip automatic snake_case conversion for Pokemon entities to use manual configuration
            if (entity.ClrType == typeof(PokemonSpeciesEntity) ||
                entity.ClrType == typeof(CapturedPokemonEntity) ||
                entity.ClrType == typeof(PokemonAbilityEntity) ||
                entity.ClrType == typeof(PokemonSpeciesAbilityEntity) ||
                entity.ClrType == typeof(DepotLocker) ||
                entity.ClrType == typeof(MailBox) ||
                entity.ClrType == typeof(DepotChest) ||
                entity.ClrType == typeof(DepotItem) ||
                entity.ClrType == typeof(MailItem) ||
                entity.ClrType == typeof(StashItem))
            {
                continue;
            }

            entity.SetTableName(entity.GetTableName().RemoveEntitySuffix().ToSnakeCase());

            foreach (var property in entity.GetProperties())
                property.SetColumnName(property.Name.ToSnakeCase());

            foreach (var key in entity.GetKeys())
                key.SetName(key.GetName().ToSnakeCase());

            foreach (var fk in entity.GetForeignKeys())
                fk.SetConstraintName(fk.GetConstraintName().ToSnakeCase());
        }

        base.OnModelCreating(modelBuilder);
    }

    public bool TableExists(string tableName)
    {
        var sql = @"
        SELECT EXISTS (
            SELECT 1 
            FROM information_schema.tables 
            WHERE table_schema = 'public' 
            AND table_name = {0}
        )";

        return Database.ExecuteSqlRaw(sql, tableName) == 1;
    }

    public DBResult ExecuteQuery(string query)
    {
        DBResult result = null;
        Database.GetDbConnection().Open();
        using var command = Database.GetDbConnection().CreateCommand();
        command.CommandText = query;
        command.CommandType = CommandType.Text;

        using var reader = command.ExecuteReaderAsync().Result;
        result = reader.HasRows ? new DBResult(reader) : null;
        Database.GetDbConnection().Close();
        return result;
    }

    public async Task<DBResult> ExecuteQueryAsync(string query)
    {
        await Database.GetDbConnection().OpenAsync();
        await using var command = Database.GetDbConnection().CreateCommand();
        command.CommandText = query;
        command.CommandType = CommandType.Text;

        await using var reader = await command.ExecuteReaderAsync();
        var result = reader.HasRows ? new DBResult(reader) : null;
        await Database.GetDbConnection().CloseAsync();
        return result;
    }
}