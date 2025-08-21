using Domain.Common.Location.Structs;
using PoriginsServer.Loaders.OTB.Parsers;
using PoriginsServer.Loaders.OTB.Structure;

namespace PoriginsServer.Loaders.OTBM.Structure.Towns;

public class TownNode
{
    public TownNode(OtbNode node)
    {
        var stream = new OtbParsingStream(node.Data);
        Id = stream.ReadUInt32();
        Name = stream.ReadString();

        Coordinate = stream.ReadCoordinate();
    }

    public uint Id { get; set; }
    public string Name { get; set; }
    public Coordinate Coordinate { get; set; }
}