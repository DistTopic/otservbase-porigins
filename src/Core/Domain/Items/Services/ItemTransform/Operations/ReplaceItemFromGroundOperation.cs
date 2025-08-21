using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types;
using Domain.Common.Contracts.Services;
using Domain.Common.Contracts.World;
using Domain.Common.Contracts.World.Tiles;
using Domain.Common.Location;
using Domain.Common.Results;

namespace Domain.Items.Services.ItemTransform.Operations;

internal static class ReplaceItemFromGroundOperation
{
    public static Result<IItem> Execute(
        IMap map,
        IStaticToDynamicTileService staticToDynamicTileService,
        IItemFactory itemFactory,
        IItem fromItem,
        IItemType toItemType)
    {
        if (fromItem.Location.Type != LocationType.Ground) return Result<IItem>.NotApplicable;

        IDynamicTile tile = null;

        if (map[fromItem.Location] is IStaticTile staticTile)
        {
            var clonnedTile = staticTile.CreateClone(fromItem.Location);
            tile = staticToDynamicTileService.TransformIntoDynamicTile(clonnedTile) as IDynamicTile;
        }
        else
        {
            tile = map[fromItem.Location] as IDynamicTile;
        }

        if (fromItem is IGround) return Result<IItem>.NotApplicable;
        if (toItemType is null) fromItem.MarkAsDeleted();

        var result = tile.UpdateItemType(fromItem, toItemType);
        if (result) return Result<IItem>.Ok(fromItem);

        var createdItem = toItemType is null ? null : itemFactory.Create(toItemType, fromItem.Location);

        tile.ReplaceItem(fromItem, createdItem);
        return Result<IItem>.Ok(createdItem);
    }
}