using Domain.Common.Contracts.World;
using Domain.Common.Location.Structs;

namespace Domain.World.Models;

public struct Town : ITown
{
    public uint Id { get; set; }
    public string Name { get; set; }
    public Coordinate Coordinate { get; set; }
}