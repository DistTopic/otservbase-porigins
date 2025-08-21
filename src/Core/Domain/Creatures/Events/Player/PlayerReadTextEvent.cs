using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items.Types;

namespace Domain.Creatures.Events.Player;

public record PlayerReadTextEvent(IPlayer Player, IReadable Readable, string Text) : IEvent;