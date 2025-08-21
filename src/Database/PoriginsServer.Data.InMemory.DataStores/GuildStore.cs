using Domain.Common.Contracts.DataStores;
using Domain.Guild;

namespace PoriginsServer.Data.InMemory.DataStores;

public class GuildStore : DataStore<GuildStore, ushort, Guild>, IGuildStore
{
}