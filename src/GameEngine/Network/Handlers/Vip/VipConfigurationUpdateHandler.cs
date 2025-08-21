using Game.Common.Contracts.Parsers;
using Game.Common.Parsers;
using Server.Contracts.Network;
using Domain.Common.Contracts.Creatures.Players;

namespace Game.Network.Handlers.Vip;

/// <summary>
/// Handler for VIP configuration update (0xE3)
/// Updates VIP system configuration settings
/// </summary>
public class VipConfigurationUpdateHandler : IInputHandler
{
    public void Handle(IPlayer player, INetworkMessage message)
    {
        if (player.VipList is not IVipGroupSystem vipSystem)
            return;

        try
        {
            // Read configuration from message
            var notifyOnLogin = message.GetBool();
            var notifyOnLogout = message.GetBool();
            var playSoundOnNotification = message.GetBool();
            var sortByStatus = message.GetBool();
            var sortByGroup = message.GetBool();
            var showOfflineTime = message.GetBool();

            // Create new configuration
            var configuration = new VipConfiguration
            {
                NotifyOnLogin = notifyOnLogin,
                NotifyOnLogout = notifyOnLogout,
                PlaySoundOnNotification = playSoundOnNotification,
                SortByStatus = sortByStatus,
                SortByGroup = sortByGroup,
                ShowOfflineTime = showOfflineTime,
                MaxVips = vipSystem.Configuration.MaxVips, // Keep existing limits
                MaxGroups = vipSystem.Configuration.MaxGroups
            };

            // Update configuration
            if (vipSystem.UpdateConfiguration(configuration))
            {
                SendConfigurationUpdate(player, configuration);
            }
            else
            {
                SendError(player, "Failed to update VIP configuration.");
            }
        }
        catch (Exception ex)
        {
            SendError(player, "Invalid configuration data.");
        }
    }

    private void SendConfigurationUpdate(IPlayer player, IVipConfiguration configuration)
    {
        var outputMessage = new NetworkMessage();
        outputMessage.AddByte(0xD3); // VIP Configuration Update
        
        outputMessage.AddBool(configuration.NotifyOnLogin);
        outputMessage.AddBool(configuration.NotifyOnLogout);
        outputMessage.AddBool(configuration.PlaySoundOnNotification);
        outputMessage.AddBool(configuration.SortByStatus);
        outputMessage.AddBool(configuration.SortByGroup);
        outputMessage.AddBool(configuration.ShowOfflineTime);

        player.Connection.Send(outputMessage);
    }

    private void SendError(IPlayer player, string errorMessage)
    {
        var outputMessage = new NetworkMessage();
        outputMessage.AddByte(0xB4); // Text Message
        outputMessage.AddByte(0x16); // Message Type: Info
        outputMessage.AddString(errorMessage);

        player.Connection.Send(outputMessage);
    }
}
