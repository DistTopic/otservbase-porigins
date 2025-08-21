using Domain.Common;
using Domain.Common.Contracts.Creatures;

namespace Domain.Creatures.Events;

public record CreatureChangedLightEvent(
    ICreature Creature) : IEvent;