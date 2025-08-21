using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Location;

namespace Domain.Creatures.Events.Player;

public record PlayerWalkEvent(IPlayer Player, Direction Direction) : IEvent;