using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Creatures.Player.Inventory;

namespace Domain.Creatures.Events.Player;

public record PlayerInventoryUpdateEvent(IPlayer Player, IItem Item, Slot Slot, bool Equip) : IEvent;