using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PoriginsServer.Data.Entities;
using Domain.Common;
using Domain.Common.Contracts.Creatures.Players;
using Domain.Common.Location.Structs;
using Domain.Common.Results;
using PoriginsServer.Loaders.Guilds;
using PoriginsServer.Loaders.Interfaces;
using PoriginsServer.Networking.Packets.Outgoing.Chat;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Commands;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Common.Contracts.Scripts;
using PoriginsServer.Server.Services;
using Serilog;

namespace PoriginsServer.Server.Commands.Player;

public class PlayerLogInCommand : ICommand
{
    private readonly IGameServer _game;
    private readonly GuildLoader _guildLoader;
    private readonly ILogger _logger;
    private readonly IEnumerable<IPlayerLoader> _playerLoaders;
    private readonly PlayerLocationResolver _playerLocationResolver;
    private readonly IScriptManager _scriptManager;

    public PlayerLogInCommand(
        IGameServer game,
        IEnumerable<IPlayerLoader> playerLoaders,
        GuildLoader guildLoader,
        PlayerLocationResolver playerLocationResolver,
        ILogger logger,
        IScriptManager scriptManager)
    {
        _game = game;
        _playerLoaders = playerLoaders;
        _guildLoader = guildLoader;
        _playerLocationResolver = playerLocationResolver;
        _logger = logger;
        _scriptManager = scriptManager;
    }

    public Result Execute(PlayerEntity playerRecord, IConnection connection)
    {
        if (playerRecord is null)
            //todo validations here
            return Result.Fail(InvalidOperation.PlayerNotFound);

        if (!_game.CreatureManager.TryGetLoggedPlayer((uint)playerRecord.Id, out var player))
        {
            _logger.Information("Creating new player instance for {PlayerName} (ID: {PlayerId})", playerRecord.Name, playerRecord.Id);
            
            _guildLoader.Load(playerRecord.GuildMember?.Guild);

            var playerLocation = _playerLocationResolver.GetPlayerLocation(playerRecord);
            if (playerLocation == Location.Zero) return Result.Fail(InvalidOperation.PlayerLocationInvalid);

            playerRecord.PosX = playerLocation.X;
            playerRecord.PosY = playerLocation.Y;
            playerRecord.PosZ = playerLocation.Z;

            // Find the first applicable player loader
            var applicableLoader = _playerLoaders.FirstOrDefault(x => x.IsApplicable(playerRecord));
            if (applicableLoader == null)
            {
                _logger.Error("No applicable PlayerLoader found for player {PlayerName}", playerRecord.Name);
                return Result.Fail(InvalidOperation.PlayerNotFound);
            }
            
            player = applicableLoader.Load(playerRecord);
        }
        else
        {
            _logger.Warning("Player {PlayerName} (ID: {PlayerId}) is already logged in! Forcing logout and reconnection.", 
                playerRecord.Name, playerRecord.Id);
            
            // Force logout the existing player to prevent duplication
            _game.CreatureManager.RemoveCreature(player);
            
            // Now create a fresh player instance
            _guildLoader.Load(playerRecord.GuildMember?.Guild);

            var playerLocation = _playerLocationResolver.GetPlayerLocation(playerRecord);
            if (playerLocation == Location.Zero) return Result.Fail(InvalidOperation.PlayerLocationInvalid);

            playerRecord.PosX = playerLocation.X;
            playerRecord.PosY = playerLocation.Y;
            playerRecord.PosZ = playerLocation.Z;

            var applicableLoader = _playerLoaders.FirstOrDefault(x => x.IsApplicable(playerRecord));
            if (applicableLoader == null)
            {
                _logger.Error("No applicable PlayerLoader found for player {PlayerName}", playerRecord.Name);
                return Result.Fail(InvalidOperation.PlayerNotFound);
            }
            
            player = applicableLoader.Load(playerRecord);
        }

        _game.CreatureManager.AddPlayer(player, connection);

        player.Login();
        
        // Load VIP groups from database first (before sending VIP list)
        if (player.Vip is IVipGroupSystem vipGroupSystem)
        {
        }
        
        // Send VIP groups first (like Canary does), then load individual VIPs
        if (player.Vip is IVipGroupSystem vipGroupSystemForSend && _game.CreatureManager.GetPlayerConnection(player.CreatureId, out var playerConnection))
        {
            // Send VIP groups list first
            var groupsPacket = new VipGroupsListPacket(vipGroupSystemForSend.Groups, vipGroupSystemForSend.MaxGroups);
            playerConnection.Send(groupsPacket);
            _logger.Debug("Sent VIP groups to player {PlayerName}: {GroupCount} groups", player.Name, vipGroupSystemForSend.Groups.Count);
        }
        
        // Load VIP list immediately (no delay needed)
        try
        {
            player.Vip.LoadVipList(playerRecord.Account.VipList.Select(x => ((uint)x.PlayerId, x.Player?.Name)));
            _logger.Information("Player {PlayerName} VIP list loaded", player.Name);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to load VIP list for player {PlayerName}", player.Name);
        }
        
        _logger.Information("Player {PlayerName} logged in", player.Name);

        var (success, current, old) = _game.CreatureManager.CheckPlayersRecord(player.WorldId).Result;

        if (success)
            _scriptManager.GlobalEvents.ExecuteRecord(current, old);

        return Result.Success;
    }
}