using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;

namespace Domain.Creatures.Events;

public record CreatureDeathEvent(ICombatActor DeadCreature, IThing Attacker) : IEvent;