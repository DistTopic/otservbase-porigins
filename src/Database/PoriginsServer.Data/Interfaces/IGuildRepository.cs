using System.Collections.Generic;
using System.Threading.Tasks;
using PoriginsServer.Data.Entities;

namespace PoriginsServer.Data.Interfaces;

public interface IGuildRepository : IBaseRepositoryNeo<GuildEntity>
{
    Task<IEnumerable<GuildEntity>> GetAll();
    Task<GuildEntity> GetByName(string name);
    Task<GuildEntity> GetById(int id);
}