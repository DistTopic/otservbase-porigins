using System;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items.Types;
using Domain.Common.Contracts.Items.Types.Usable;
using Domain.Common.Contracts.Services;
using Domain.Depot;
using PoriginsServer.Networking.Packets.Incoming;
using PoriginsServer.Networking.Packets.Outgoing.Market;
using PoriginsServer.Networking.Packets.Outgoing.Stash;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Commands;
using PoriginsServer.Server.Common.Contracts.Scripts;

namespace PoriginsServer.Server.Commands.Player.UseItem;

public class PlayerUseItemCommand : ICommand
{
    private readonly ItemFinderService _itemFinderService;
    private readonly PlayerOpenDepotCommand _playerOpenDepotCommand;
    private readonly IPlayerUseService _playerUseService;
    private readonly IScriptManager _scriptManager;
    private readonly IWalkToMechanism _walkToMechanism;
    private readonly IGameServer _game;

    public PlayerUseItemCommand(
        IPlayerUseService playerUseService,
        PlayerOpenDepotCommand playerOpenDepotCommand,
        ItemFinderService itemFinderService,
        IScriptManager scriptManager,
        IWalkToMechanism walkToMechanism,
        IGameServer game)
    {
        _playerUseService = playerUseService;
        _playerOpenDepotCommand = playerOpenDepotCommand;
        _itemFinderService = itemFinderService;
        _scriptManager = scriptManager;
        _walkToMechanism = walkToMechanism;
        _game = game;
        _scriptManager = scriptManager;
        _walkToMechanism = walkToMechanism;
    }

    public void Execute(IPlayer player, UseItemPacket useItemPacket)
    {
        var item = _itemFinderService.Find(player, useItemPacket.Location, useItemPacket.ClientId);

        Action action;

        switch (item)
        {
            case null:
                return;
            case Depot depot:
                action = () => _playerOpenDepotCommand.Execute(player, depot, useItemPacket);
                break;
            case IContainer container:
                action = () => _playerUseService.Use(player, container, useItemPacket.Index);
                break;
            case IUsableOn usableOn:
                action = () => _playerUseService.Use(player, usableOn, player);
                break;
            default:
                // Check for special depot items (Market, Stash)
                if (IsSpecialDepotItem(useItemPacket.ClientId))
                {
                    action = () => HandleSpecialDepotItem(player, useItemPacket.ClientId);
                }
                else
                {
                    action = () => _playerUseService.Use(player, item);
                }
                break;
        }

        if (_scriptManager.Actions.HasAction(item))
            action = () => _scriptManager.Actions.UseItem(player, useItemPacket.Location, useItemPacket.StackPosition,
                useItemPacket.Index, item);

        if (!player.Location.IsNextTo(item.Location))
        {
            _walkToMechanism.WalkTo(player, action, item.Location);
            return;
        }

        action();
    }

    private bool IsSpecialDepotItem(ushort clientId)
    {
        return clientId == 14405 || // ITEM_MARKET
               clientId == 14403;   // ITEM_STASH
    }

    private void HandleSpecialDepotItem(IPlayer player, ushort clientId)
    {
        switch (clientId)
        {
            case 14405: // ITEM_MARKET
                OpenMarket(player);
                break;
            case 14403: // ITEM_STASH
                OpenStash(player);
                break;
        }
    }

    private void OpenMarket(IPlayer player)
    {
        // Get player connection to send packet
        if (!_game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection))
            return;

        // Send market enter packet to client (opens market interface)
        connection.OutgoingPackets.Enqueue(new MarketEnterPacket());
        connection.Send();
    }

    private void OpenStash(IPlayer player)
    {
        // Get player connection to send packet
        if (!_game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection))
            return;

        // Send supply stash packet to client (opens stash interface)
        connection.OutgoingPackets.Enqueue(new SupplyStashPacket());
        connection.Send();
    }
}