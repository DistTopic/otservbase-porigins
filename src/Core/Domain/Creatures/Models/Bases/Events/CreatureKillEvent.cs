using Domain.Common;
using Domain.Common.Contracts.Creatures;

namespace Domain.Creatures.Models.Bases.Events;

public record CreatureKillEvent(ICombatActor Killer, ICombatActor Victim, bool LastHit, bool Unjustified) : IEvent;