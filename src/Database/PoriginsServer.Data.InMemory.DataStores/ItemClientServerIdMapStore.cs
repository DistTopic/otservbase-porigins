using Domain.Common.Contracts.DataStores;

namespace PoriginsServer.Data.InMemory.DataStores;

public class ItemClientServerIdMapStore : DataStore<ItemClientServerIdMapStore, ushort, ushort>,
    IItemClientServerIdMapStore
{
}