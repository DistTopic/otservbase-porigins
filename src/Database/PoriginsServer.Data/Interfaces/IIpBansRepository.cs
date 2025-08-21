using System.Threading.Tasks;
using PoriginsServer.Data.Entities;

namespace PoriginsServer.Data.Interfaces;

public interface IIpBansRepository : IBaseRepositoryNeo<IpBanEntity>
{
    Task<IpBanEntity> ExistBan(string Ip);
}