using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Tasks;

namespace PoriginsServer.Networking.Handlers.Player.Market;

/// <summary>
/// Handles player leaving market interface
/// Based on Canary's Player::sendMarketLeave implementation
/// </summary>
public class PlayerMarketLeaveHandler : PacketHandler
{
    private readonly IGameServer _game;

    public PlayerMarketLeaveHandler(IGameServer game)
    {
        _game = game;
    }

    public override void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        if (!_game.CreatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        // Following Canary pattern: player leaves market and closes any market dialogs
        // This would call player->setInMarket(false) and send market leave packet
        // For now, we'll implement basic functionality

        // TODO: Implement full market leave logic:
        // 1. Set player market state to false  
        // 2. Close any open market offers/dialogs
        // 3. Send market leave packet to client
        
        // Placeholder implementation
        // player.LeaveMarket();
    }
}
