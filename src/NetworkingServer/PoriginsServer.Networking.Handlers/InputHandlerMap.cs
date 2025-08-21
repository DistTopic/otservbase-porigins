using System;
using System.Collections.Generic;
using PoriginsServer.Networking.Handlers.Chat;
using PoriginsServer.Networking.Handlers.Custom;
using PoriginsServer.Networking.Handlers.LogIn;
using PoriginsServer.Networking.Handlers.Player;
using PoriginsServer.Networking.Handlers.Player.Bless;
using PoriginsServer.Networking.Handlers.Player.DailyReward;
using PoriginsServer.Networking.Handlers.Player.Quest;
using PoriginsServer.Networking.Handlers.Player.Store;
using PoriginsServer.Networking.Handlers.Player.Movement;
using PoriginsServer.Networking.Handlers.Player.Party;
using PoriginsServer.Networking.Handlers.Player.Market;
using PoriginsServer.Networking.Handlers.Player.QuickLoot;
using PoriginsServer.Networking.Handlers.Player.Stash;
using PoriginsServer.Networking.Handlers.Player.VipGroups;
using PoriginsServer.Networking.Handlers.Reports;
using PoriginsServer.Networking.Handlers.Server;
using PoriginsServer.Networking.Handlers.Shop;
using PoriginsServer.Networking.Handlers.Trade;
using PoriginsServer.Server.Common.Contracts.Network.Enums;

namespace PoriginsServer.Networking.Handlers;

public static class InputHandlerMap
{
    public static readonly IReadOnlyDictionary<GameIncomingPacketType, Type> Data =
        new Dictionary<GameIncomingPacketType, Type>
        {
            [GameIncomingPacketType.PlayerLoginRequest] = typeof(AccountLoginHandler),
            [GameIncomingPacketType.PlayerLogIn] = typeof(PlayerLogInHandler),
            [GameIncomingPacketType.ChangeModes] = typeof(PlayerChangesModeHandler),
            [GameIncomingPacketType.PlayerLogOut] = typeof(PlayerLogOutHandler),
            [GameIncomingPacketType.StopAllActions] = typeof(StopAllActionsHandler),
            [GameIncomingPacketType.WalkEast] = typeof(PlayerMoveHandler),
            [GameIncomingPacketType.WalkWest] = typeof(PlayerMoveHandler),
            [GameIncomingPacketType.WalkSouth] = typeof(PlayerMoveHandler),
            [GameIncomingPacketType.WalkNorth] = typeof(PlayerMoveHandler),
            [GameIncomingPacketType.WalkNorteast] = typeof(PlayerMoveHandler),
            [GameIncomingPacketType.WalkNorthwest] = typeof(PlayerMoveHandler),
            [GameIncomingPacketType.WalkSoutheast] = typeof(PlayerMoveHandler),
            [GameIncomingPacketType.WalkSouthwest] = typeof(PlayerMoveHandler),
            [GameIncomingPacketType.TurnEast] = typeof(PlayerTurnHandler),
            [GameIncomingPacketType.TurnWest] = typeof(PlayerTurnHandler),
            [GameIncomingPacketType.TurnNorth] = typeof(PlayerTurnHandler),
            [GameIncomingPacketType.TurnSouth] = typeof(PlayerTurnHandler),
            [GameIncomingPacketType.AutoMove] = typeof(PlayerAutoWalkHandler),
            [GameIncomingPacketType.Ping] = typeof(PlayerPingResponseHandler),
            [GameIncomingPacketType.CancelAutoWalk] = typeof(PlayerCancelAutoWalkHandler),
            [GameIncomingPacketType.ItemUse] = typeof(PlayerUseItemHandler),
            [GameIncomingPacketType.ItemUseOn] = typeof(PlayerUseOnItemHandler),
            [GameIncomingPacketType.ItemUseOnCreature] = typeof(PlayerUseOnCreatureHandler),
            [GameIncomingPacketType.ContainerClose] = typeof(PlayerCloseContainerHandler),
            [GameIncomingPacketType.ContainerUp] = typeof(PlayerGoBackContainerHandler),
            [GameIncomingPacketType.ItemThrow] = typeof(PlayerThrowItemHandler),
            [GameIncomingPacketType.Attack] = typeof(PlayerAttackHandler),
            [GameIncomingPacketType.LookAt] = typeof(PlayerLookAtHandler),
            [GameIncomingPacketType.Speech] = typeof(PlayerSayHandler),
            [GameIncomingPacketType.ChannelOpenPrivate] = typeof(PlayerOpenPrivateChannelHandler),
            [GameIncomingPacketType.ChannelListRequest] = typeof(PlayerChannelListRequestHandler),
            [GameIncomingPacketType.ChannelOpen] = typeof(PlayerOpenChannelHandler),
            [GameIncomingPacketType.ChannelClose] = typeof(PlayerCloseChannelHandler),
            [GameIncomingPacketType.AddVip] = typeof(PlayerAddVipHandler),
            [GameIncomingPacketType.RemoveVip] = typeof(PlayerRemoveVipHandler),
            [GameIncomingPacketType.EditVip] = typeof(VipDescriptionUpdateHandler),
            // VIP Groups handlers
            [GameIncomingPacketType.VipGroupActions] = typeof(VipGroupActionsHandler),
            [GameIncomingPacketType.VipPlayerMoveToGroup] = typeof(VipPlayerMoveToGroupHandler),
            [GameIncomingPacketType.VipStatusRequest] = typeof(VipStatusRequestHandler),
            [GameIncomingPacketType.VipConfigurationUpdate] = typeof(VipConfigurationUpdateHandler),
            [GameIncomingPacketType.VipDescriptionUpdate] = typeof(VipDescriptionUpdateHandler),
            // BugTracker packet - often ignored or used for debugging
            [GameIncomingPacketType.BugTracker] = typeof(BugTrackerHandler),
            [GameIncomingPacketType.NpcChannelClose] = typeof(PlayerCloseNpcChannelHandler),
            [GameIncomingPacketType.CloseShop] = typeof(PlayerCloseShopHandler),
            [GameIncomingPacketType.PlayerSale] = typeof(PlayerSaleHandler),
            [GameIncomingPacketType.PlayerPurchase] = typeof(PlayerPurchaseHandler),
            [GameIncomingPacketType.PartyInvite] = typeof(PlayerInviteToPartyHandler),
            [GameIncomingPacketType.PartyRevoke] = typeof(PlayerRevokeInvitePartyHandler),
            [GameIncomingPacketType.PartyJoin] = typeof(PlayerJoinPartyHandler),
            [GameIncomingPacketType.PartyLeave] = typeof(PlayerLeavePartyHandler),
            [GameIncomingPacketType.PartyPassLeadership] = typeof(PlayerPassPartyLeadershipHandler),
            [GameIncomingPacketType.EnableSharedExp] = typeof(PartyEnableSharedExperienceHandler),
            [GameIncomingPacketType.WindowText] = typeof(PlayerWriteEventHandler),
            [GameIncomingPacketType.OutfitChangeRequest] = typeof(PlayerRequestOutFitHandler),
            [GameIncomingPacketType.OutfitChangeCompleted] = typeof(PlayerChangeCompletedOutFitHandler),
            [GameIncomingPacketType.TradeRequest] = typeof(TradeRequestHandler),
            [GameIncomingPacketType.TradeCancel] = typeof(TradeCancelHandler),
            [GameIncomingPacketType.TradeAccept] = typeof(TradeAcceptHandler),
            [GameIncomingPacketType.NewPing] = typeof(NetworkPingHandler),
            [GameIncomingPacketType.ExtendedOpcode] = typeof(ExtendedOpcodeHandler),
            [GameIncomingPacketType.ReportBug] = typeof(PlayerReportBugHandler),
            [GameIncomingPacketType.DailyRewardCollect] = typeof(PlayerDailyRewardHandler),
            [GameIncomingPacketType.RequestBless] = typeof(RequestBlessHandler),
            [GameIncomingPacketType.RequestQuestLog] = typeof(RequestQuestLogHandler),
            // Market handlers for protocol 1098
            [GameIncomingPacketType.MarketLeave] = typeof(PlayerMarketLeaveHandler),
            [GameIncomingPacketType.MarketBrowse] = typeof(PlayerMarketBrowseHandler),
            [GameIncomingPacketType.MarketCreate] = typeof(PlayerMarketCreateHandler),
            [GameIncomingPacketType.MarketCancel] = typeof(PlayerMarketCancelHandler),
            [GameIncomingPacketType.MarketAccept] = typeof(PlayerMarketAcceptHandler),
            // Quick Loot handler for protocol 1098
            [GameIncomingPacketType.QuickLoot] = typeof(QuickLootHandler),
            // Stash handler for protocol 1098
            [GameIncomingPacketType.UseStash] = typeof(PlayerUseStashHandler),
            [GameIncomingPacketType.ClientEnterGame] = typeof(ClientEnterGameHandler),
            [GameIncomingPacketType.OpenStore] = typeof(OpenStoreHandler),
            [GameIncomingPacketType.RequestStoreOffers] = typeof(RequestStoreOffersHandler),
            [GameIncomingPacketType.Disconnect] = typeof(DisconnectHandler),
            [GameIncomingPacketType.PingBack] = typeof(PlayerPingBackResponseHandler)
        };
}