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

public class PlayerLoader : IPlayerLoader
{
    private readonly GameConfiguration _gameConfiguration;
    protected readonly ChatChannelFactory ChatChannelFactory;
    protected readonly IChatChannelStore ChatChannelStore;
    protected readonly ICreatureFactory CreatureFactory;
    protected readonly IGroupStore GroupStore;
    protected readonly IGuildStore GuildStore;
    protected readonly IItemFactory ItemFactory;
    protected readonly ILogger Logger;
    protected readonly IMapTool MapTool;
    protected readonly IVocationStore VocationStore;
    protected readonly Domain.World.World World;

    [SuppressMessage("ReSharper", "MemberCanBeProtected.Global")]
    public PlayerLoader(IItemFactory itemFactory, ICreatureFactory creatureFactory,
        ChatChannelFactory chatChannelFactory,
        IChatChannelStore chatChannelStore,
        IGuildStore guildStore,
        IVocationStore vocationStore,
        IGroupStore groupStore,
        IMapTool mapTool,
        Domain.World.World world,
        ILogger logger,
        GameConfiguration gameConfiguration)
    {
        ItemFactory = itemFactory;
        CreatureFactory = creatureFactory;
        ChatChannelFactory = chatChannelFactory;
        ChatChannelStore = chatChannelStore;
        GuildStore = guildStore;
        VocationStore = vocationStore;
        GroupStore = groupStore;
        MapTool = mapTool;
        World = world;
        Logger = logger;
        _gameConfiguration = gameConfiguration;
    }

    public virtual bool IsApplicable(PlayerEntity player)
    {
        // Accept all player groups for normal login - VIP system uses separate tables (accounts_vip_list, etc.)
        // The player group (1=player, 6=admin, etc.) is NOT related to VIP system
        var result = player != null; // Accept all valid players for login
        return result;
    }

    public virtual IPlayer Load(PlayerEntity playerEntity)
    {
        if (Guard.IsNull(playerEntity)) return null;

        var vocation = GetVocation(playerEntity);
        var group = GetGroup(playerEntity);
        var town = GetTown(playerEntity);

        var playerLocation =
            new Location((ushort)playerEntity.PosX, (ushort)playerEntity.PosY, (byte)playerEntity.PosZ);

        var currentTile = GetCurrentTile(playerLocation);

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
            playerEntity.Online,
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

        // Only set current tile if it exists (for online players or valid map positions)
        if (currentTile != null)
        {
            player.SetCurrentTile(currentTile);
        }

        // Set GuildRank if player is in a guild
        if (playerEntity.GuildMember?.Rank != null)
        {
            var guildRank = playerEntity.GuildMember.Rank;
            player.GuildRank = new Domain.Guild.GuildRankInfo((ushort)guildRank.Id, guildRank.Name, (byte)guildRank.Level);
        }

        // Add player to guild member lists if they have a guild
        if (player.Guild is not null)
            player.Guild.AddMember(player);

        AddRegenerationCondition(playerEntity, player);

        try
        {
            // Use the existing ConvertToInventory method - it properly creates inventory with items
            var inventoryWithItems = ConvertToInventory(player, playerEntity);
            
            // Replace the empty inventory from constructor with the loaded one
            player.AddInventory(inventoryWithItems);
        }
        catch (Exception ex)
        {
            Logger.Error(ex, "PlayerLoader: Exception loading inventory for player {PlayerName}", player.Name);
        }

        SetNumberOfKills(playerEntity, player);

        AddExistingPersonalChannels(player);

        player.LoadBank(playerEntity.BankAmount);

        return CreatureFactory.CreatePlayer(player);
    }

    private static void SetNumberOfKills(PlayerEntity playerEntity, IPlayer player)
    {
        var killsLastDay = 0;
        var killsLastWeek = 0;
        var killsLastMonth = 0;
        
        // Check if KillsLastMonth is not null before iterating
        if (playerEntity.KillsLastMonth != null)
        {
            foreach (var kill in playerEntity.KillsLastMonth)
            {
                if (kill.DeathDateTime >= DateTime.Now.AddDays(-1)) killsLastDay++;
                if (kill.DeathDateTime >= DateTime.Now.AddDays(-7)) killsLastWeek++;
                if (kill.DeathDateTime >= DateTime.Now.AddMonths(-1)) killsLastMonth++;
            }
        }

        player.SetNumberOfKills(killsLastDay, killsLastWeek, killsLastMonth);
    }

    protected ITown GetTown(PlayerEntity playerEntity)
    {
        if (!World.TryGetTown((ushort)playerEntity.TownId, out var town))
            Logger.Error("player town not found: {PlayerModelTownId}", playerEntity.TownId);
        return town;
    }

    protected IVocation GetVocation(PlayerEntity playerEntity)
    {
        if (!VocationStore.TryGetValue(playerEntity.Vocation, out var vocation))
            Logger.Error("Player vocation not found: {PlayerModelVocation}", playerEntity.Vocation);
        return vocation;
    }

    protected Group GetGroup(PlayerEntity playerEntity)
    {
        if (!GroupStore.TryGetValue(playerEntity.Group, out var group))
            Logger.Error("Player group not found: {PlayerModelGroup}", playerEntity.Group);
        return group;
    }

    protected IDynamicTile GetCurrentTile(Location location)
    {
        World.TryGetTile(ref location, out var dynamicTile);
        return dynamicTile as IDynamicTile;
    }

    private static void AddRegenerationCondition(PlayerEntity playerEntity, IPlayer player)
    {
        if (playerEntity.RemainingRecoverySeconds != 0)
        {
            player.AddCondition(
                new Condition(ConditionType.Regeneration, (uint)(playerEntity.RemainingRecoverySeconds * 1000),
                    player.SetAsHungry));
            return;
        }

        player.SetAsHungry();
    }

    /// <summary>
    ///     Adds all PersonalChatChannel assemblies to Player
    /// </summary>
    protected virtual void AddExistingPersonalChannels(IPlayer player)
    {
        if (player is null) return;

        var personalChannels = GameAssemblyCache.Cache
            .Where(x => typeof(PersonalChatChannel).IsAssignableFrom(x));
        foreach (var channel in personalChannels)
        {
            if (channel == typeof(PersonalChatChannel)) continue;

            var createdChannel = ChatChannelFactory.Create(channel, null, player);
            player.Channels.AddPersonalChannel(createdChannel);
        }
        
        // Add administrators to all available channels
        if (player.Group?.Access == true)
            AddAdminToAllChannels(player);
    }
    
    protected virtual void AddAdminToAllChannels(IPlayer admin)
    {
        var allChannels = ChatChannelStore.All;

        foreach (var channel in allChannels)
        {
            channel.AddUser(admin);
        }
    }

    protected Dictionary<SkillType, ISkill> ConvertToSkills(PlayerEntity playerRecord)
    {
        return new Dictionary<SkillType, ISkill>
        {
            [SkillType.Axe] = new Skill(SkillType.Axe, (ushort)playerRecord.SkillAxe, playerRecord.SkillAxeTries)
                { GetIncreaseRate = () => _gameConfiguration.SkillsRate["axe"] },

            [SkillType.Club] = new Skill(SkillType.Club, (ushort)playerRecord.SkillClub, playerRecord.SkillClubTries)
                { GetIncreaseRate = () => _gameConfiguration.SkillsRate["club"] },

            [SkillType.Distance] = new Skill(SkillType.Distance, (ushort)playerRecord.SkillDist,
                    playerRecord.SkillDistTries)
                { GetIncreaseRate = () => _gameConfiguration.SkillsRate["distance"] },

            [SkillType.Fishing] = new Skill(SkillType.Fishing, (ushort)playerRecord.SkillFishing,
                    playerRecord.SkillFishingTries)
                { GetIncreaseRate = () => _gameConfiguration.SkillsRate["fishing"] },

            [SkillType.Fist] = new Skill(SkillType.Fist, (ushort)playerRecord.SkillFist, playerRecord.SkillFistTries)
                { GetIncreaseRate = () => _gameConfiguration.SkillsRate["fist"] },

            [SkillType.Shielding] = new Skill(SkillType.Shielding, (ushort)playerRecord.SkillShielding,
                    playerRecord.SkillShieldingTries)
                { GetIncreaseRate = () => _gameConfiguration.SkillsRate["shielding"] },

            [SkillType.Level] = new Skill(SkillType.Level, playerRecord.Level, playerRecord.Experience),

            [SkillType.Magic] =
                new Skill(SkillType.Magic, (ushort)playerRecord.MagicLevel, playerRecord.MagicLevelTries)
                    { GetIncreaseRate = () => _gameConfiguration.SkillsRate["magic"] },

            [SkillType.Sword] =
                new Skill(SkillType.Sword, (ushort)playerRecord.SkillSword, playerRecord.SkillSwordTries)
                    { GetIncreaseRate = () => _gameConfiguration.SkillsRate["sword"] }
        };
    }

    protected Dictionary<uint, int> ConvertToStorages(PlayerEntity playerRecord)
    {
        return playerRecord.PlayerStorages?.ToDictionary(c => c.Key, c => c.Value);
    }

    protected IInventory ConvertToInventory(IPlayer player, PlayerEntity playerRecord)
    {
        try
        {
            var inventory = new Dictionary<Slot, (IItem Item, ushort Id)>();
            var attrs = new Dictionary<ItemTypeAttribute, IConvertible> { { ItemTypeAttribute.Count, 0 } };

            if (playerRecord.PlayerInventoryItems == null)
            {
                return new Inventory(player, inventory);
            }

            foreach (var item in playerRecord.PlayerInventoryItems)
        {
            attrs[ItemTypeAttribute.Count] = (byte)item.Amount;
            
            // Protocol 1098 supports slots 1-15 (Head to Ext4) based on otclient-4.0b3 and pokedashpota1.02_server
            var location = item.SlotId <= 15 ? Location.Inventory((Slot)item.SlotId) : Location.Container(0, 0);

            //todo: check this, if need pass Metadata to itemFactory.Create
            var createdItem = ItemFactory.Create((ushort)item.ServerId, location, null, null, item.GetAttributes(),
                item.GetCustomAttributes());

            var createdItemIsPickupable = createdItem?.IsPickupable ?? false;

            if (!createdItemIsPickupable) 
                continue;

            if (item.SlotId == (int)Slot.Backpack)
            {
                if (createdItem is not IContainer container) continue;

                ItemEntityParser.BuildContainer(container, playerRecord.PlayerItems.ToList(), location, ItemFactory);
            }

            inventory.Add((Slot)item.SlotId, (createdItem, (ushort)item.ServerId));
        }

        return new Inventory(player, inventory);
        }
        catch (Exception ex)
        {
            return new Inventory(player, new Dictionary<Slot, (IItem Item, ushort Id)>());
        }
    }
}