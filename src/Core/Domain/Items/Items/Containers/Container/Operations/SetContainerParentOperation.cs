using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Location.Structs;
using Domain.Creatures.Player.Inventory;

namespace Domain.Items.Items.Containers.Container.Operations;

internal static class SetContainerParentOperation
{
    public static void SetParent(Container container, IThing thing)
    {
        container.Parent = thing;
        if (container.Parent is IPlayer) container.Location = new Location(Slot.Backpack);
        container.SetOwner(container.RootParent);
    }
}