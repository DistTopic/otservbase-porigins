using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Spells;

namespace Domain.Spells.Events;

public record SpellFailedToCastEvent(ICombatActor Caster, ISpell Spell, InvalidOperation Error) : IEvent;