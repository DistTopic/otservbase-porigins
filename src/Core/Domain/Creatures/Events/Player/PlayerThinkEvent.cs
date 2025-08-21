using Domain.Common;
using Domain.Common.Contracts.Creatures;

namespace Domain.Creatures.Events.Player;

public record PlayerThinkEvent(IPlayer Player, int Interval) : IEvent;