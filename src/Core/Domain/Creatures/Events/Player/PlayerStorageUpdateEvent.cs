using Domain.Common;
using Domain.Common.Contracts.Creatures;

namespace Domain.Creatures.Events.Player;

public record PlayerStorageUpdateEvent(IPlayer Player, uint Key, int Value, int OldValue, ulong CurrentTime) : IEvent;