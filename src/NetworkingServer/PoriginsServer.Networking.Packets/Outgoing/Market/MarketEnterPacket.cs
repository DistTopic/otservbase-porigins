using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Outgoing.Market;

/// <summary>
/// Market Enter packet for protocol 1098
/// Sends market enter notification to client to open market interface
/// Based on Canary's Player::sendMarketEnter implementation
/// Protocol: OTClient-CPP GameServerMarketEnter (0xF6)
/// </summary>
public class MarketEnterPacket : OutgoingPacket
{
    /// <summary>
    /// Initializes a new instance of the MarketEnterPacket
    /// </summary>
    public MarketEnterPacket()
    {
    }

    public override void WriteToMessage(INetworkMessage message)
    {
        message.AddByte((byte)GameOutgoingPacketType.MarketEnter);
        
        // Based on otclient-cpp parseMarketEnterOld protocol for version 1098:
        // Protocol < 1281 uses parseMarketEnterOld which expects:
        // - UInt64: balance (player's available money)
        // - UInt8: vocation (always sent for parseMarketEnterOld)
        // - UInt8: offers count
        // - UInt16: depot items count
        // - For each depot item: UInt16 itemId + UInt16 count
        
        // For protocol 1098: balance + vocation + offers + depot items
        message.AddUInt64(100000); // Balance - placeholder value
        message.AddByte(1);        // Vocation - placeholder value (1 = sorcerer)
        message.AddByte(0);        // Offers count
        message.AddUInt16(0);      // Depot items count
    }
}
