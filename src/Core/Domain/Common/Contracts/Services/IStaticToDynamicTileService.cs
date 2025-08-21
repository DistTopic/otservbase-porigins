using Domain.Common.Contracts.World.Tiles;

namespace Domain.Common.Contracts.Services;

public interface IStaticToDynamicTileService
{
    ITile TransformIntoDynamicTile(ITile tile);
}