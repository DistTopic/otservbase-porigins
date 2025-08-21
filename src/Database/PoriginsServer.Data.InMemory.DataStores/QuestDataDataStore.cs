using Domain.Common.Contracts.DataStores;
using Domain.Common.Item;

namespace PoriginsServer.Data.InMemory.DataStores;

public class QuestDataDataStore : DataStore<QuestDataDataStore, (ushort ActionId, uint UniqueId), QuestData>,
    IQuestDataStore
{
}