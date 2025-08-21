using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Incoming.Chat;

public struct VipGroupActionsPacket
{
    public VipGroupActionsPacket(IReadOnlyNetworkMessage message)
    {
        Action = message.GetByte();
        
        switch (Action)
        {
            case 0x01: // Create group
                GroupName = message.GetString();
                GroupIconId = message.GetByte();
                break;
                
            case 0x02: // Edit group
                GroupId = message.GetByte();
                GroupName = message.GetString();
                GroupIconId = message.GetByte();
                break;
                
            case 0x03: // Remove group
                GroupId = message.GetByte();
                GroupName = "";
                GroupIconId = 0;
                break;
                
            default:
                GroupId = 0;
                GroupName = "";
                GroupIconId = 0;
                break;
        }
    }

    public byte Action { get; }
    public byte GroupId { get; }
    public string GroupName { get; }
    public byte GroupIconId { get; }
}
