using Game.Common.Contracts.Parsers;
using Game.Common.Parsers;
using Server.Contracts.Network;
using Domain.Common.Contracts.Creatures.Players;

namespace Game.Network.Handlers.Vip;

/// <summary>
/// Handler for VIP description update (0xE4)
/// Updates description/note for a VIP player
/// </summary>
public class VipDescriptionUpdateHandler : IInputHandler
{
    public void Handle(IPlayer player, INetworkMessage message)
    {
        if (player.VipList is not IVipGroupSystem vipSystem)
            return;

        try
        {
            var playerId = message.GetUInt32();
            var description = message.GetString();

            // Validate description length
            if (description.Length > 128)
            {
                SendError(player, "Description is too long (maximum 128 characters).");
                return;
            }

            // Check if player is in VIP list
            if (!vipSystem.IsInVip(playerId))
            {
                SendError(player, "Player is not in your VIP list.");
                return;
            }

            // Update description
            if (vipSystem.SetVipDescription(playerId, description))
            {
                SendDescriptionUpdate(player, playerId, description);
            }
            else
            {
                SendError(player, "Failed to update VIP description.");
            }
        }
        catch (Exception ex)
        {
            SendError(player, "Invalid description data.");
        }
    }

    private void SendDescriptionUpdate(IPlayer player, uint playerId, string description)
    {
        var outputMessage = new NetworkMessage();
        outputMessage.AddByte(0xD4); // VIP Description Update
        
        outputMessage.AddUInt32(playerId);
        outputMessage.AddString(description);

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
