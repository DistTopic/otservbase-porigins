using System;
using Microsoft.Extensions.DependencyInjection;
using Domain.Common.Contracts.Items.Types.Usable;
using Domain.Common.Contracts.World;
using Domain.Common.Services;
using Domain.Items.Events;
using Domain.Items.Items.Attributes;
using Domain.Items.Items.UsableItems;
using Domain.Items.Items.UsableItems.Runes;
using Domain.SafeTrade;
using Domain.Spells.Entities;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Events.Combat;
using PoriginsServer.Server.Events.Creature;
using PoriginsServer.Server.Events.Items;
using PoriginsServer.Server.Events.Player;
using PoriginsServer.Server.Events.Player.Trade;
using PoriginsServer.Server.Events.Server;
using PoriginsServer.Server.Events.Tiles;
using PoriginsServer.Server.Services;

namespace PoriginsServer.Server.Events.Subscribers;

public sealed class EventSubscriber
{
    private readonly IServiceProvider _container;
    private readonly FieldRuneUsedEventHandler _fieldRuneUsedEventHandler;
    private readonly IGameServer _gameServer;
    private readonly ItemStartedDecayingEventHandler _itemStartedDecayingEventHandler;
    private readonly ItemUsedEventHandler _itemUsedEventHandler;
    private readonly ItemUsedOnTileEventHandler _itemUsedOnTileEventHandler;

    private readonly IMap _map;
    private readonly SafeTradeSystem _tradeSystem;

    public EventSubscriber(IMap map, IGameServer gameServer, IServiceProvider container, SafeTradeSystem tradeSystem,
        ItemStartedDecayingEventHandler itemStartedDecayingEventHandler,
        ItemUsedOnTileEventHandler itemUsedOnTileEventHandler, FieldRuneUsedEventHandler fieldRuneUsedEventHandler,
        ItemUsedEventHandler itemUsedEventHandler)
    {
        _map = map;
        _gameServer = gameServer;
        _container = container;
        _tradeSystem = tradeSystem;
        _itemStartedDecayingEventHandler = itemStartedDecayingEventHandler;
        _itemUsedOnTileEventHandler = itemUsedOnTileEventHandler;
        _fieldRuneUsedEventHandler = fieldRuneUsedEventHandler;
        _itemUsedEventHandler = itemUsedEventHandler;
    }

    public void AttachEvents()
    {
        _map.OnCreatureAddedOnMap += (creature, cylinder) =>
            _container.GetRequiredService<CreatureAddedOnMapEventHandler>().Execute(creature, cylinder);

        _map.OnCreatureAddedOnMap += (creature, _) =>
            _container.GetRequiredService<PlayerSelfAppearOnMapEventHandler>().Execute(creature);

        _map.OnThingRemovedFromTile += _container.GetRequiredService<ThingRemovedFromTileEventHandler>().Execute;
        _map.OnCreatureMoved += _container.GetRequiredService<CreatureMovedEventHandler>().Execute;
        _map.OnThingMovedFailed += _container.GetRequiredService<InvalidOperationEventHandler>().Execute;
        _map.OnThingAddedToTile += _container.GetRequiredService<ThingAddedToTileEventHandler>().Execute;
        _map.OnThingUpdatedOnTile += _container.GetRequiredService<ThingUpdatedOnTileEventHandler>().Execute;

        BaseSpell.OnSpellInvoked += _container.GetRequiredService<SpellInvokedEventHandler>().Execute;

        OperationFailService.OnOperationFailed +=
            _container.GetRequiredService<PlayerOperationFailedEventHandler>().Execute;
        OperationFailService.OnInvalidOperation +=
            _container.GetRequiredService<PlayerOperationFailedEventHandler>().Execute;
        NotificationSenderService.OnNotificationSent +=
            _container.GetRequiredService<NotificationSentEventHandler>().Execute;
        _gameServer.OnOpened += _container.GetRequiredService<ServerOpenedEventHandler>().Execute;

        Decayable.OnStarted += _itemStartedDecayingEventHandler.Execute;

        IConsumable.OnUsed += _itemUsedEventHandler.Execute;
        FieldRune.OnUsedOnTile += _fieldRuneUsedEventHandler.Execute;

        AddTradeHandlers();
    }

    private void AddTradeHandlers()
    {
        _tradeSystem.OnClosed += _container.GetRequiredService<TradeClosedEventHandler>().Execute;
        _tradeSystem.OnTradeRequest += _container.GetRequiredService<TradeRequestedEventHandler>().Execute;
    }
}