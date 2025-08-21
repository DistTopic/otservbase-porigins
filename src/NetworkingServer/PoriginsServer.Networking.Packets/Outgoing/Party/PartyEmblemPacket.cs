using Domain.Common.Contracts.Creatures;
using Domain.Party;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Outgoing.Party;

public class PartyEmblemPacket : OutgoingPacket
{
    private readonly ICreature creature;
    private readonly PartyEmblem emblem;

    public PartyEmblemPacket(ICreature creature, PartyEmblem emblem)
    {
        this.creature = creature;
        this.emblem = emblem;
    }

    public override void WriteToMessage(INetworkMessage message)
    {
        message.AddByte((byte)GameOutgoingPacketType.CreatureEmblem);
        message.AddUInt32(creature.CreatureId);
        message.AddByte((byte)emblem);
    }
}