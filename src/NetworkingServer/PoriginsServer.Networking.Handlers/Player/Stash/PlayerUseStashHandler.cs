using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Tasks;

namespace PoriginsServer.Networking.Handlers.Player.Stash;

/// <summary>
/// Handles stash usage from client
/// Based on Canary's stash implementation
/// </summary>
public class PlayerUseStashHandler : PacketHandler
{
    private readonly IGameServer _game;

    public PlayerUseStashHandler(IGameServer game)
    {
        _game = game;
    }

    public override void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        if (!_game.CreatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        try
        {
            // Read stash action from client
            // Based on otclient-cpp Supply_Stash_Actions_t enum:
            // SUPPLY_STASH_ACTION_STOW_ITEM = 0
            // SUPPLY_STASH_ACTION_STOW_CONTAINER = 1  
            // SUPPLY_STASH_ACTION_STOW_STACK = 2
            // SUPPLY_STASH_ACTION_WITHDRAW = 3
            
            var action = message.GetByte();
            
            switch (action)
            {
                case 0: // Stow item
                    {
                        var fromPosition = message.GetLocation(); // Source position
                        var itemId = message.GetUInt16(); // Item ID
                        var fromStackPos = message.GetByte(); // Stack position
                        var count = message.GetByte(); // Item count
                        
                        // TODO: Implement stow item to stash
                        // 1. Validate item can be stowed
                        // 2. Remove item from player inventory/container
                        // 3. Add item to player's stash
                        // 4. Send stash update to client
                        
                        // player.StowItemToStash(fromPosition, itemId, fromStackPos, count);
                        break;
                    }
                case 1: // Stow container
                    {
                        var fromPosition = message.GetLocation(); // Container position
                        var fromStackPos = message.GetByte(); // Stack position
                        
                        // TODO: Implement stow entire container to stash
                        // player.StowContainerToStash(fromPosition, fromStackPos);
                        break;
                    }
                case 2: // Stow stack
                    {
                        var fromPosition = message.GetLocation(); // Source position
                        var itemId = message.GetUInt16(); // Item ID
                        var fromStackPos = message.GetByte(); // Stack position
                        
                        // TODO: Implement stow entire stack to stash
                        // player.StowStackToStash(fromPosition, itemId, fromStackPos);
                        break;
                    }
                case 3: // Withdraw from stash
                    {
                        var itemId = message.GetUInt16(); // Item ID to withdraw
                        var count = message.GetUInt32(); // Amount to withdraw
                        var stackPos = message.GetByte(); // Stack position for placement
                        
                        // TODO: Implement withdraw from stash
                        // 1. Check if player has item in stash
                        // 2. Check if player has inventory space
                        // 3. Remove item from stash
                        // 4. Add item to player inventory
                        // 5. Send stash update to client
                        
                        // player.WithdrawFromStash(itemId, count, stackPos);
                        break;
                    }
                default:
                    // Unknown stash action
                    break;
            }
        }
        catch
        {
            // Handle malformed packet
            connection.Close();
        }
    }
}
