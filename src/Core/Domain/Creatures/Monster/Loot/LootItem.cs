using Domain.Common.Contracts.Items;

namespace Domain.Creatures.Monster.Loot;

public record LootItem(IItemType ItemType, byte Amount, uint Chance, LootItem[] Items);