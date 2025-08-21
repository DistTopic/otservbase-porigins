using Domain.Common.Contracts.Items;

namespace Domain.Common.Contracts.DataStores;

public interface ICoinTypeStore : IDataStore<ushort, IItemType>
{
}