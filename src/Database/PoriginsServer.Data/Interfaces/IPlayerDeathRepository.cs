using System.Collections.Generic;
using PoriginsServer.Data.Entities;
using Domain.Common.Combat;
using Domain.Common.Contracts.Creatures;

namespace PoriginsServer.Data.Interfaces;

public interface IPlayerDeathRepository : IBaseRepositoryNeo<PlayerDeathEntity>
{
    IEnumerable<PlayerDeathEntity> GetPlayerKills(int playerId);
    new void Save(IPlayer deadPlayer, DamageRecordResult damageRecordResult);
}