using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Tasks;

namespace PoriginsServer.Networking.Handlers.Player.Market;

/// <summary>
/// Handles market offer acceptance from client
/// Based on Canary's market accept implementation
/// </summary>
public class PlayerMarketAcceptHandler : PacketHandler
{
    private readonly IGameServer _game;

    public PlayerMarketAcceptHandler(IGameServer game)
    {
        _game = game;
    }

    public override void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        if (!_game.CreatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        try
        {
            // Read market accept offer data from client
            var timestamp = message.GetUInt32(); // Offer timestamp
            var counter = message.GetUInt16(); // Offer counter
            var amount = message.GetUInt16(); // Amount to accept (can be partial)
            
            // TODO: Implement market offer acceptance
            // Following Canary pattern:
            // 1. Find the offer by timestamp and counter
            // 2. Verify the offer is valid and available
            // 3. Check if player has required funds/space
            // 4. Execute the transaction
            // 5. Update offer amount or remove if fully accepted
            // 6. Transfer items/money between players
            // 7. Send market accept result to client
            // 8. Add transaction to market history
            
            // player.AcceptMarketOffer(timestamp, counter, amount);
        }
        catch
        {
            // Handle malformed packet
            connection.Close();
        }
    }
}
