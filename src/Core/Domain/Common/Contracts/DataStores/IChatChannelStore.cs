using Domain.Chat;

namespace Domain.Common.Contracts.DataStores;

public interface IChatChannelStore : IDataStore<ushort, ChatChannel>
{
}