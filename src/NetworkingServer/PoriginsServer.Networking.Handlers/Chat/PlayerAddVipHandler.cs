using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PoriginsServer.Data.Entities;
using PoriginsServer.Data.Interfaces;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Creatures.Players;
using Domain.Common.Helpers;
using PoriginsServer.Loaders.Interfaces;
using PoriginsServer.Networking.Packets.Incoming.Chat;
using PoriginsServer.Networking.Packets.Outgoing;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Tasks;
using Serilog;

namespace PoriginsServer.Networking.Handlers.Chat;

public class PlayerAddVipHandler : PacketHandler
{
    private readonly IGameServer _game;
    private readonly ILogger _logger;
    private readonly IEnumerable<IPlayerLoader> _playerLoaders;
    private readonly IPlayerRepository _playerRepository;

    public PlayerAddVipHandler(IGameServer game, IPlayerRepository playerRepository,
        IEnumerable<IPlayerLoader> playerLoaders, ILogger logger)
    {
        _game = game;
        _playerRepository = playerRepository;
        _playerLoaders = playerLoaders;
        _logger = logger;
    }

    public override async void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        if (Guard.AnyNull(connection, message)) return;

        if (!_game.CreatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        var addVipPacket = new AddVipPacket(message);

        if (addVipPacket.Name?.Length > 20) return;

        var vipPlayer = await GetVipPlayer(addVipPacket);

        if (vipPlayer is null)
        {
            connection.Send(new TextMessagePacket("A player with this name does not exist.",
                TextMessageOutgoingType.Small));
            return;
        }

        // Check if this is an enhanced VIP system request with group specification
        byte targetGroupId = 0; // Default group
        
        // Try to read additional group ID if present (extended packet format)
        try
        {
            if (message.BytesRead < message.Length)
            {
                targetGroupId = message.GetByte();
            }
        }
        catch
        {
            // Fallback to default group if no group specified
            targetGroupId = 0;
        }

        // Use enhanced VIP system if available
        if (player.Vip is IVipGroupSystem vipGroupSystem)
        {
            _game.Dispatcher.AddEvent(new Event(() => vipGroupSystem.AddToVip(vipPlayer, targetGroupId)));
        }
        else
        {
            _game.Dispatcher.AddEvent(new Event(() => player.Vip.AddToVip(vipPlayer)));
        }
    }

    private async Task<IPlayer> GetVipPlayer(AddVipPacket addVipPacket)
    {
        if (Guard.IsNull(addVipPacket)) return null;

        // First, try to get player if it is already loaded in the game (online)
        if (_game.CreatureManager.TryGetPlayer(addVipPacket.Name, out var vipPlayer)) 
        {
            _logger.Debug("VIP player {PlayerName} found online", addVipPacket.Name);
            return vipPlayer;
        }

        // If player is not online, load from database for VIP purposes
        var playerRecord = await GetPlayerRecord(addVipPacket);
        if (playerRecord is null) 
        {
            _logger.Debug("VIP player {PlayerName} not found in database", addVipPacket.Name);
            return null;
        }

        // For offline players, create a minimal player object for VIP purposes
        try
        {
            vipPlayer = await CreateVipPlayerFromRecord(playerRecord);
            _logger.Debug("VIP player {PlayerName} created from database record", addVipPacket.Name);
            return vipPlayer;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to create VIP player {PlayerName} from database", addVipPacket.Name);
            return null;
        }
    }

    private async Task<IPlayer> CreateVipPlayerFromRecord(PlayerEntity playerRecord)
    {
        // Use VipPlayerLoader specifically, or fallback to any available loader
        var vipLoader = _playerLoaders.FirstOrDefault(x => x.GetType().Name == "VipPlayerLoader");
        var playerLoader = vipLoader ?? _playerLoaders.FirstOrDefault(x => x.IsApplicable(playerRecord));
        
        if (playerLoader is null)
        {
            throw new InvalidOperationException($"No suitable player loader found for player {playerRecord.Name}");
        }

        return playerLoader.Load(playerRecord);
    }

    private async Task<PlayerEntity> GetPlayerRecord(AddVipPacket addVipPacket)
    {
        PlayerEntity playerRecord = null;

        try
        {
            playerRecord = await _playerRepository.GetByName(addVipPacket.Name);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Unable to retrieve player record");
        }

        return playerRecord;
    }
}