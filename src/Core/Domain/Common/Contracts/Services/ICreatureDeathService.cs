using Domain.Common.Combat;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;

namespace Domain.Common.Contracts.Services;

public interface ICreatureDeathService
{
    void Handle(ICombatActor deadCreature, IThing by, List<DamageRecord> damageRecords);
}