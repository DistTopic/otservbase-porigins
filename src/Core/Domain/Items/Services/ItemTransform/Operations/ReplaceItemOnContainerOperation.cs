using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types;
using Domain.Common.Location;
using Domain.Common.Results;

namespace Domain.Items.Services.ItemTransform.Operations;

internal static class ReplaceItemOnContainerOperation
{
    public static Result<IItem> Execute(IPlayer by, IItemFactory itemFactory, IItem fromItem, IItemType toItemType)
    {
        if (fromItem.Location.Type != LocationType.Container) return Result<IItem>.NotApplicable;

        var container = by?.Containers[fromItem.Location.ContainerId];

        container ??= fromItem.CanBeMoved && fromItem.Owner is IContainer owner ? owner : null;

        if (container is null) return Result<IItem>.NotApplicable;

        var updated = container.UpdateItem(fromItem, toItemType);
        if (updated) return Result<IItem>.Ok(fromItem);

        container.RemoveItem(fromItem, fromItem.Amount);

        if (toItemType is null) return Result<IItem>.Ok(null);

        var createdItem = itemFactory.Create(toItemType, fromItem.Location);
        if (createdItem is null) return Result<IItem>.Ok(null);

        var result = container.AddItem(createdItem, true);
        if (result.Succeeded) return Result<IItem>.Ok(createdItem);

        var tileResult = by?.Tile?.AddItem(createdItem);

        if (!tileResult.HasValue) return Result<IItem>.Ok(null);

        return tileResult.Value.Succeeded
            ? Result<IItem>.Ok(createdItem)
            : Result<IItem>.Fail(tileResult.Value.Error);
    }
}