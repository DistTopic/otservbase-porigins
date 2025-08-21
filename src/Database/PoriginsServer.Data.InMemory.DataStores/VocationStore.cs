using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.DataStores;

namespace PoriginsServer.Data.InMemory.DataStores;

public class VocationStore : DataStore<VocationStore, byte, IVocation>, IVocationStore
{
}