using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Items;

namespace PoriginsServer.Data.InMemory.DataStores;

public class CoinTypeStore : DataStore<CoinTypeStore, ushort, IItemType>, ICoinTypeStore
{
}