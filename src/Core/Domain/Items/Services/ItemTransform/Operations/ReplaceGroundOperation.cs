using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types;
using Domain.Common.Contracts.World;
using Domain.Common.Contracts.World.Tiles;
using Domain.Common.Location;
using Domain.Common.Results;

namespace Domain.Items.Services.ItemTransform.Operations;

internal static class ReplaceGroundOperation
{
    public static Result<IItem> Execute(IMap map, IMapService mapService, IItem fromItem, IItem createdItem)
    {
        if (fromItem.Location.Type != LocationType.Ground) return Result<IItem>.NotApplicable;
        if (map[fromItem.Location] is not IDynamicTile) return Result<IItem>.NotApplicable;

        if (fromItem is not IGround) return Result<IItem>.NotApplicable;
        if (createdItem is not IGround createdGround) return Result<IItem>.NotApplicable;

        mapService.ReplaceGround(fromItem.Location, createdGround);
        return Result<IItem>.Ok(createdGround);
    }
}