using PoriginsServer.Data.Entities;
using Domain.Common.Contracts.Creatures;

namespace PoriginsServer.Loaders.Interfaces;

public interface IPlayerLoader
{
    IPlayer Load(PlayerEntity playerEntity);
    bool IsApplicable(PlayerEntity player);
}