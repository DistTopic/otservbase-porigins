using Microsoft.EntityFrameworkCore;
using PoriginsServer.Data.Contexts;
using PoriginsServer.Data.Factory;

namespace PoriginsServer.Data.Providers.SQLite;

public static class DbContextFactoryExtensions
{
    public static DbContextOptions<NeoContext> UseSQLite(this DbContextFactory factory, string name)
    {
        var builder = new DbContextOptionsBuilder<NeoContext>();
        builder.UseSqlite(name);

        return builder.Options;
    }
}