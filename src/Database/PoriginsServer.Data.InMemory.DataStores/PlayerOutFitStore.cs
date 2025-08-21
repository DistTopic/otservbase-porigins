using System.Collections.Generic;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.DataStores;
using Domain.Creatures.Player;

namespace PoriginsServer.Data.InMemory.DataStores;

public class PlayerOutFitStore : DataStore<PlayerOutFitStore, Gender, IEnumerable<IPlayerOutFit>>, IPlayerOutFitStore
{
}