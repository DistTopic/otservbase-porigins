using Domain.Common;
using Domain.Common.Combat.Structs;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;

namespace Domain.Creatures.Events;

public record CreatureInjuredEvent(IThing Enemy, ICreature Victim, CombatDamageList DamageList) : IEvent;