using Domain.Common.Contracts.Creatures;

namespace Domain.Common.Contracts.Services;

public interface ISummonService
{
    IMonster Summon(ICreature master, string summonName);
}