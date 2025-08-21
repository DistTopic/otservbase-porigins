using Domain.Common.Creatures;
using Domain.Common.Location.Structs;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Outgoing.Effect;

public class MagicEffectPacket : OutgoingPacket
{
    private readonly EffectT effect;
    private readonly Location location;

    public MagicEffectPacket(Location location, EffectT effect)
    {
        this.location = location;
        this.effect = effect;
    }

    public override void WriteToMessage(INetworkMessage message)
    {
        if (effect is 0 or (EffectT)byte.MaxValue) return;

        message.AddByte((byte)GameOutgoingPacketType.MagicEffect);
        message.AddLocation(location);
        message.AddByte((byte)effect);
    }
}