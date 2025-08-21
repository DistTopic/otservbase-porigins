using Domain.Common;
using Domain.Common.Contracts.Creatures;

namespace Domain.Creatures.Models.Bases.Events;

public record CreatureConditionAddedEvent(ICreature Creature, ICondition Condition) : IEvent;

public record CreatureConditionRemovedEvent(ICreature Creature, ICondition Condition) : IEvent;