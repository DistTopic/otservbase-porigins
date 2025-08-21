using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.DataStores;

namespace PoriginsServer.Data.InMemory.DataStores;

public class NpcTypeStore : DataStore<NpcTypeStore, string, INpcType>, INpcTypeStore
{
}