using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Location.Structs;

namespace Domain.Creatures.Events.Player;

public record PlayerRotateItemEvent(IPlayer Player, IItem Item, Location Position) : IEvent;