using Domain.Common;
using Domain.Common.Contracts.Creatures;

namespace Domain.Creatures.Models.Bases.Events;

public record CreatureHealthChangedEvent(ICombatActor Actor, uint OldHealth, uint NewHealth) : IEvent;