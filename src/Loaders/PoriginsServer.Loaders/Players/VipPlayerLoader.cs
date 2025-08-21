using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using PoriginsServer.Data.Entities;
using PoriginsServer.Data.Extensions;
using PoriginsServer.Data.Parsers;
using Domain.Chat;
using Domain.Chat.Factory;
using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types;
using Domain.Common.Contracts.World;
using Domain.Common.Contracts.World.Tiles;
using Domain.Common.Creatures;
using Domain.Common.Helpers;
using Domain.Common.Item;
using Domain.Common.Location.Structs;
using Domain.Creatures.Conditions.Enums;
using Domain.Creatures.Conditions.Implementations;
using Domain.Creatures.Player;
using Domain.Creatures.Player.Inventory;
using Domain.Creatures.Player.Outfit;
using PoriginsServer.Loaders.Interfaces;
using Serilog;

namespace PoriginsServer.Loaders.Players;

/// <summary>
/// Specialized PlayerLoader for VIP purposes that can load offline players
/// without requiring map placement or full game state
/// </summary>
public class VipPlayerLoader : PlayerLoader
{
    public VipPlayerLoader(IItemFactory itemFactory, ICreatureFactory creatureFactory,
        ChatChannelFactory chatChannelFactory,
        IChatChannelStore chatChannelStore,
        IGuildStore guildStore,
        IVocationStore vocationStore,
        IGroupStore groupStore,
        IMapTool mapTool,
        Domain.World.World world,
        ILogger logger,
        GameConfiguration gameConfiguration)
        : base(itemFactory, creatureFactory, chatChannelFactory, chatChannelStore, guildStore, 
               vocationStore, groupStore, mapTool, world, logger, gameConfiguration)
    {
    }

    public override bool IsApplicable(PlayerEntity player)
    {
        // This loader is only for VIP system offline loading, NOT for login
        // It should never be used for actual player login since it doesn't load inventory
        // Return false to ensure the regular PlayerLoader is used for all logins
        return false;
    }

    public override IPlayer Load(PlayerEntity playerEntity)
    {
        if (Guard.IsNull(playerEntity)) return null;

        var vocation = GetVocation(playerEntity);
        var group = GetGroup(playerEntity);
        var town = GetTown(playerEntity);

        var playerLocation =
            new Location((ushort)playerEntity.PosX, (ushort)playerEntity.PosY, (byte)playerEntity.PosZ);

        var premiumTimeDays = (ushort)(playerEntity.Account?.PremiumTimeEndAt is null
            ? 0
            : (playerEntity.Account.PremiumTimeEndAt.Value - DateTime.Now).TotalDays);

        var player = new Player(
            (uint)playerEntity.Id,
            playerEntity.Name,
            playerEntity.ChaseMode,
            playerEntity.Capacity,
            playerEntity.Health,
            playerEntity.MaxHealth,
            vocation,
            group,
            playerEntity.Gender,
            false, // Force offline for VIP loading
            playerEntity.Mana,
            playerEntity.MaxMana,
            playerEntity.FightMode,
            playerEntity.Soul,
            vocation.SoulMax,
            ConvertToSkills(playerEntity),
            ConvertToStorages(playerEntity),
            playerEntity.StaminaMinutes,
            new Outfit
            {
                Addon = (byte)playerEntity.LookAddons,
                Body = (byte)playerEntity.LookBody,
                Feet = (byte)playerEntity.LookFeet,
                Head = (byte)playerEntity.LookHead,
                Legs = (byte)playerEntity.LookLegs,
                LookType = (ushort)playerEntity.LookType
            },
            0,
            playerLocation,
            MapTool,
            town)
        {
            PremiumTime = premiumTimeDays,
            AccountId = (uint)playerEntity.AccountId,
            WorldId = playerEntity.WorldId,
            Guild = GuildStore.Get((ushort)(playerEntity.GuildMember?.GuildId ?? 0)),
            GuildId = (ushort)(playerEntity.GuildMember?.GuildId ?? 0),
            GuildLevel = (ushort)(playerEntity.GuildMember?.RankId ?? 0)
        };

        player.PlayerSkull = new PlayerSkull(player, playerEntity.Skull, playerEntity.SkullEndsAt);

        // For VIP purposes, we don't need to set current tile
        // This prevents NullReferenceException for offline players

        // Set GuildRank if player is in a guild
        if (playerEntity.GuildMember?.Rank != null)
        {
            var guildRank = playerEntity.GuildMember.Rank;
            player.GuildRank = new Domain.Guild.GuildRankInfo((ushort)guildRank.Id, guildRank.Name, (byte)guildRank.Level);
        }

        // Don't add to guild member lists for VIP-only loading
        // Don't add regeneration conditions for VIP-only loading  
        // Don't load inventory for VIP-only loading
        // Don't add personal channels for VIP-only loading
        // Don't load bank for VIP-only loading

        return CreatureFactory.CreatePlayer(player);
    }
}
