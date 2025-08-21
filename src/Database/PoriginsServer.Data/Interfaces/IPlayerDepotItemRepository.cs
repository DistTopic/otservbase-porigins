using System.Collections.Generic;
using System.Threading.Tasks;
using PoriginsServer.Data.Entities;
using Domain.Common.Contracts.Creatures;
using Domain.Depot;

namespace PoriginsServer.Data.Interfaces;

public interface IPlayerDepotItemRepository : IBaseRepositoryNeo<PlayerDepotItemEntity>
{
    Task<IEnumerable<PlayerDepotItemEntity>> GetByPlayerId(uint id);
    Task Save(IPlayer player, Depot depot);
}