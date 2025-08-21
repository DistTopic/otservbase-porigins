using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Outgoing.Stash;

/// <summary>
/// Supply Stash packet for protocol 1098
/// Sends stash data to client to open stash interface
/// Based on Canary's Player::sendSupplyStash implementation
/// Protocol: OTClient-CPP GameServerSupplyStash (0x29)
/// </summary>
public class SupplyStashPacket : OutgoingPacket
{
    /// <summary>
    /// Initializes a new instance of the SupplyStashPacket
    /// </summary>
    public SupplyStashPacket()
    {
    }

    public override void WriteToMessage(INetworkMessage message)
    {
        message.AddByte((byte)GameOutgoingPacketType.SupplyStash);
        
        // Based on otclient-cpp parseSupplyStash protocol structure:
        // - UInt16: items count (number of different items in stash)
        // - For each item:
        //   - UInt16: item id
        //   - UInt32: item amount
        // - UInt16: free slots (only for protocol < 1410, which includes 1098)
        
        message.AddUInt16(0);    // Item count - empty stash for now
        message.AddUInt16(2000); // Free slots (required for protocol 1098 < 1410)
    }
}
