using Domain.Creatures.Player;

namespace Domain.Common.Contracts.DataStores;

public interface IGroupStore : IDataStore<byte, Group>, IDataStore
{
}