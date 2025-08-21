using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Tasks;

namespace PoriginsServer.Networking.Handlers.Player.Market;

/// <summary>
/// Handles market offer cancellation from client
/// Based on Canary's market cancel implementation
/// </summary>
public class PlayerMarketCancelHandler : PacketHandler
{
    private readonly IGameServer _game;

    public PlayerMarketCancelHandler(IGameServer game)
    {
        _game = game;
    }

    public override void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        if (!_game.CreatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        try
        {
            // Read market cancel offer data from client
            var timestamp = message.GetUInt32(); // Offer timestamp (unique identifier)
            var counter = message.GetUInt16(); // Offer counter
            
            // TODO: Implement market offer cancellation
            // Following Canary pattern:
            // 1. Find the offer by timestamp and counter
            // 2. Verify the offer belongs to the player
            // 3. Remove offer from market
            // 4. Return items/money to player
            // 5. Send market cancel result to client
            
            // player.CancelMarketOffer(timestamp, counter);
        }
        catch
        {
            // Handle malformed packet
            connection.Close();
        }
    }
}
