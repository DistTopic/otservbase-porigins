using Domain.Common.Contracts.Creatures;
using Domain.Creatures.Player;

namespace Domain.Common.Contracts.DataStores;

public interface IPlayerOutFitStore : IDataStore<Gender, IEnumerable<IPlayerOutFit>>
{
}