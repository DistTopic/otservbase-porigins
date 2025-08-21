using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items.Types;
using Domain.Common.Contracts.World.Tiles;

namespace Domain.Common.Contracts.World;

public interface IMapService
{
    void ReplaceGround(Location.Structs.Location location, IGround ground);
    ITile GetFinalTile(Location.Structs.Location location);

    bool GetNeighbourAvailableTile(Location.Structs.Location location, ICreature creature, ITileEnterRule rule,
        out ITile foundTile);
}