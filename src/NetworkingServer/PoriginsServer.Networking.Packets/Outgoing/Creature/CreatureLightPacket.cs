using Domain.Common.Contracts.Creatures;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Outgoing.Creature;

public class CreatureLightPacket : OutgoingPacket
{
    private readonly IPlayer player;

    public CreatureLightPacket(IPlayer player)
    {
        this.player = player;
    }

    public override void WriteToMessage(INetworkMessage message)
    {
        message.AddByte((byte)GameOutgoingPacketType.CreatureLight);

        message.AddUInt32(player.CreatureId);
        message.AddByte(player.LightLevel); // light level
        message.AddByte(player.LightColor); // color
    }
}