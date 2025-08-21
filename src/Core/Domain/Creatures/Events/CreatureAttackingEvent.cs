using Domain.Common;
using Domain.Common.Contracts.Items;
using Domain.Common.Creatures;
using Domain.Common.Item;
using Domain.Common.Location.Structs;

namespace Domain.Creatures.Events;

public record CreatureAttackingEvent(
    IThing Aggressor,
    IThing Target,
    ShootType ShootType,
    EffectT Effect,
    bool AttackMissed,
    Location[] Area = null) : IEvent;