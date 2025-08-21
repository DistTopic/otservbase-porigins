using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items.Types;
using Domain.Creatures.Monster.Loot;

namespace Domain.Common.Contracts.Items;

public interface ILootContainer : IContainer
{
    Loot Loot { get; }
    bool LootCreated { get; }

    bool CanBeOpenedBy(IPlayer player);
    void MarkAsLootCreated();
}