using Domain.Common.Contracts.DataStores;
using Domain.Creatures.Player;

namespace PoriginsServer.Data.InMemory.DataStores;

public class GroupStore : DataStore<GroupStore, byte, Group>, IGroupStore
{
}