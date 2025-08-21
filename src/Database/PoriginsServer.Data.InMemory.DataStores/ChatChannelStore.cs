using Domain.Chat;
using Domain.Common.Contracts.DataStores;

namespace PoriginsServer.Data.InMemory.DataStores;

public class ChatChannelStore : DataStore<ChatChannelStore, ushort, ChatChannel>, IChatChannelStore
{
}