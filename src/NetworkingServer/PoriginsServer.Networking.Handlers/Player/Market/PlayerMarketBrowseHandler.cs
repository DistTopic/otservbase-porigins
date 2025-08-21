using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Tasks;

namespace PoriginsServer.Networking.Handlers.Player.Market;

/// <summary>
/// Handles market browse requests from client
/// Based on Canary's market browse implementation for protocol 1098
/// </summary>
public class PlayerMarketBrowseHandler : PacketHandler
{
    private readonly IGameServer _game;

    public PlayerMarketBrowseHandler(IGameServer game)
    {
        _game = game;
    }

    public override void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        if (!_game.CreatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        // Read market browse data from client message
        // Following Canary pattern for market protocol
        
        try
        {
            // Market browse can be for:
            // 1. Browse specific item offers
            // 2. Browse own offers
            // 3. Browse own history
            
            var browseType = message.GetByte(); // Browse type (0 = item, 1 = own offers, 2 = own history)
            
            switch (browseType)
            {
                case 0: // Browse item offers
                    {
                        var itemId = message.GetUInt16();
                        var tier = message.GetByte(); // Item tier
                        
                        // TODO: Implement market item browse
                        // 1. Get buy offers for itemId
                        // 2. Get sell offers for itemId  
                        // 3. Send market browse item packet to client
                        // player.BrowseMarketItem(itemId, tier);
                        
                        break;
                    }
                case 1: // Browse own offers
                    {
                        // TODO: Implement own offers browse
                        // 1. Get player's active buy offers
                        // 2. Get player's active sell offers
                        // 3. Send market browse own offers packet
                        // player.BrowseOwnMarketOffers();
                        
                        break;
                    }
                case 2: // Browse own history
                    {
                        // TODO: Implement own history browse
                        // 1. Get player's market history (completed transactions)
                        // 2. Send market browse own history packet
                        // player.BrowseOwnMarketHistory();
                        
                        break;
                    }
            }
        }
        catch
        {
            // Handle malformed packet
            connection.Close();
        }
    }
}
