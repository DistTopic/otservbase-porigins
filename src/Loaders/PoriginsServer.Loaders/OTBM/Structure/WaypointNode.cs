using Domain.Common.Location.Structs;
using PoriginsServer.Loaders.OTB.Parsers;
using PoriginsServer.Loaders.OTB.Structure;

namespace PoriginsServer.Loaders.OTBM.Structure;

public struct WaypointNode
{
    public string Name { get; set; }
    public Coordinate Coordinate { get; set; }

    public WaypointNode(OtbNode node)
    {
        var stream = new OtbParsingStream(node.Data);

        Name = stream.ReadString();

        Coordinate = stream.ReadCoordinate();
    }
}