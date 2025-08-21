using Domain.Common.Contracts.Creatures;

namespace Domain.Common.Contracts.DataStores;

public interface IMonsterTypeStore : IDataStore<string, IMonsterType>
{
}