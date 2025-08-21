using Microsoft.EntityFrameworkCore;
using PoriginsServer.Data.Contexts;
using PoriginsServer.Data.Factory;

namespace PoriginsServer.Data.Providers.PostgreSQL;

public static class DbContextFactoryExtensions
{
    public static DbContextOptions<NeoContext> UsePostgreSQL(this DbContextFactory factory, string name)
    {
        var builder = new DbContextOptionsBuilder<NeoContext>();
        builder.UseNpgsql(name);

        return builder.Options;
    }
}