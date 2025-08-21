using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using PoriginsServer.Data.Entities;

namespace PoriginsServer.Data.Interfaces;

public interface IWorldRepository : IBaseRepositoryNeo<WorldEntity>
{
}