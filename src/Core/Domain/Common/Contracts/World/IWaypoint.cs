using Domain.Common.Location.Structs;

namespace Domain.Common.Contracts.World;

public interface IWaypoint
{
    string Name { get; set; }
    Coordinate Coordinate { get; set; }
}