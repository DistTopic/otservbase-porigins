using Domain.Common.Location.Structs;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Outgoing.Effect;

public class DistanceEffectPacket : OutgoingPacket
{
    private readonly byte effect;
    private readonly Location location;
    private readonly Location toLocation;

    public DistanceEffectPacket(Location location, Location toLocation, byte effect)
    {
        this.location = location;
        this.toLocation = toLocation;
        this.effect = effect;
    }

    public override void WriteToMessage(INetworkMessage message)
    {
        message.AddByte((byte)GameOutgoingPacketType.DistanceShootEffect);
        message.AddLocation(location);
        message.AddLocation(toLocation);
        message.AddByte(effect);
    }
}