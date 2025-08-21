using Domain.Common.Contracts.Creatures;
using Domain.Creatures.Player.Outfit;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Incoming.Player;

public class PlayerChangeOutFitPacket : IncomingPacket
{
    public PlayerChangeOutFitPacket(IReadOnlyNetworkMessage message)
    {
        Outfit = new Outfit
        {
            LookType = message.GetUInt16(),
            Head = message.GetByte(),
            Body = message.GetByte(),
            Legs = message.GetByte(),
            Feet = message.GetByte(),
            Addon = message.GetByte()
        };
        
        Mount = message.GetUInt16(); // Mount ID
    }

    public IOutfit Outfit { get; set; }
    public ushort Mount { get; set; } // Mount ID
}