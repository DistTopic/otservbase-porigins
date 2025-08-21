using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Items;

namespace PoriginsServer.Data.InMemory.DataStores;

public class ItemTypeStore : DataStore<ItemTypeStore, ushort, IItemType>, IItemTypeStore
{
}