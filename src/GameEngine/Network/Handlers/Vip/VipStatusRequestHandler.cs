using Game.Common.Contracts.Parsers;
using Game.Common.Parsers;
using Server.Contracts.Network;
using Domain.Common.Contracts.Creatures.Players;

namespace Game.Network.Handlers.Vip;

/// <summary>
/// Handler for VIP status request (0xE2)
/// Sends VIP list with status information and groups
/// </summary>
public class VipStatusRequestHandler : IInputHandler
{
    public void Handle(IPlayer player, INetworkMessage message)
    {
        if (player.VipList is not IVipGroupSystem vipSystem)
            return;

        SendVipList(player, vipSystem);
    }

    private void SendVipList(IPlayer player, IVipGroupSystem vipSystem)
    {
        var outputMessage = new NetworkMessage();
        outputMessage.AddByte(0xD2); // VIP List

        // Send groups first
        var groups = vipSystem.GetAllGroups().ToList();
        outputMessage.AddByte((byte)groups.Count);

        foreach (var group in groups)
        {
            outputMessage.AddByte(group.GroupId);
            outputMessage.AddString(group.Name);
            outputMessage.AddByte(group.IconId);
            outputMessage.AddBool(group.IsExpanded);
            
            // Group notification settings
            if (group.NotificationSettings != null)
            {
                outputMessage.AddBool(group.NotificationSettings.NotifyOnLogin);
                outputMessage.AddBool(group.NotificationSettings.NotifyOnLogout);
                outputMessage.AddBool(group.NotificationSettings.PlaySound);
            }
            else
            {
                outputMessage.AddBool(false);
                outputMessage.AddBool(false);
                outputMessage.AddBool(false);
            }
        }

        // Send VIP list with status
        var sortedVips = vipSystem.GetSortedVips().ToList();
        outputMessage.AddUInt16((ushort)sortedVips.Count);

        foreach (var vipStatus in sortedVips)
        {
            outputMessage.AddUInt32(vipStatus.PlayerId);
            outputMessage.AddString(vipStatus.Name);
            outputMessage.AddString(vipStatus.Description);
            outputMessage.AddByte(vipStatus.GroupId);
            outputMessage.AddBool(vipStatus.IsOnline);
            
            if (vipStatus.IsOnline)
            {
                outputMessage.AddUInt16(vipStatus.Level);
                outputMessage.AddString(vipStatus.Vocation);
                
                // Status flags
                outputMessage.AddByte((byte)vipStatus.StatusFlags);
            }
            else
            {
                // Last seen timestamp
                var lastSeen = vipStatus.LastSeen;
                outputMessage.AddUInt32((uint)((DateTimeOffset)lastSeen).ToUnixTimeSeconds());
            }
        }

        // Send configuration
        var config = vipSystem.Configuration;
        outputMessage.AddBool(config.NotifyOnLogin);
        outputMessage.AddBool(config.NotifyOnLogout);
        outputMessage.AddBool(config.PlaySoundOnNotification);
        outputMessage.AddBool(config.SortByStatus);
        outputMessage.AddBool(config.SortByGroup);
        outputMessage.AddByte(config.MaxVips);
        outputMessage.AddByte(config.MaxGroups);

        player.Connection.Send(outputMessage);
    }
}
