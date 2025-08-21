using Microsoft.EntityFrameworkCore;
using PoriginsServer.Data.Contexts;
using PoriginsServer.Data.Factory;

namespace PoriginsServer.Data.Providers.InMemory;

public static class DbContextFactoryExtensions
{
    public static DbContextOptions<NeoContext> UseInMemory(this DbContextFactory factory, string name)
    {
        var builder = new DbContextOptionsBuilder<NeoContext>();
        builder.UseInMemoryDatabase(name);

        return builder.Options;
    }
}