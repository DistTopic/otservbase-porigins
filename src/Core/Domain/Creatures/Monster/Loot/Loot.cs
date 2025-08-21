using Domain.Common.Contracts.Creatures;

namespace Domain.Creatures.Monster.Loot;

public record Loot(LootItem[] Items, HashSet<ICreature> Owners = null);