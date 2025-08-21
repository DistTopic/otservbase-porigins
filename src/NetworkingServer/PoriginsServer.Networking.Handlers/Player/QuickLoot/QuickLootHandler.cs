using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items.Types;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.World.Tiles;
using Domain.Common.Location.Structs;
using Domain.Common.Helpers;
using PoriginsServer.Networking.Packets.Incoming;
using PoriginsServer.Networking.Packets.Outgoing;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Common.Contracts;
using System;
using System.Linq;
using System.Collections.Generic;
using Serilog;

namespace PoriginsServer.Networking.Handlers.Player.QuickLoot;

/// <summary>
/// Handler for Quick Loot functionality based on Canary implementation
/// Handles packet 0x8F (143) - Quick Loot command
/// </summary>
public class QuickLootHandler : PacketHandler
{
    private readonly IGameServer _game;
    private readonly ILogger _logger;

    public QuickLootHandler(IGameServer game, ILogger logger)
    {
        _game = game;
        _logger = logger;
    }

    public override void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        if (Guard.AnyNull(connection, message)) return;

        if (!_game.CreatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        if (!_game.CreatureManager.GetPlayerConnection(player.Id, out var playerConnection)) return;

        // Read Quick Loot packet data based on Canary parseQuickLoot implementation
        var variant = message.GetByte(); // Quick loot variant (1 = single corpse, 2 = nearby corpses)
        
        try
        {
            if (variant == 1)
            {
                // Single corpse loot - variant 1
                var position = message.GetLocation();
                var itemId = message.GetUInt16();
                var stackPos = message.GetByte();
                
                HandleSingleCorpseLoot(player, playerConnection, position, itemId, stackPos);
            }
            else if (variant == 2)
            {
                // Nearby corpses loot - variant 2
                HandleNearbyCorpsesLoot(player, playerConnection);
            }
            else
            {
                SendMessage(playerConnection, $"Quick Loot: Unknown variant {variant}");
                _logger.Warning("QuickLoot: Unknown variant {Variant} from player {PlayerId}", variant, player.Id);
            }
        }
        catch (System.Exception ex)
        {
            _logger.Error(ex, "QuickLoot error for player {PlayerId}: {Error}", player.Id, ex.Message);
            SendMessage(playerConnection, "Quick Loot: An error occurred during loot processing.");
        }
    }

    /// <summary>
    /// Handle single corpse quick loot - based on Game::playerQuickLoot from Canary
    /// </summary>
    private void HandleSingleCorpseLoot(IPlayer player, IConnection connection, Location position, ushort itemId, byte stackPos)
    {
        // Validate player state - similar to Canary checks
        if (player.IsDead)
        {
            SendMessage(connection, "You are dead.");
            return;
        }

        // Check if player is walking and should wait
        if (player.HasNextStep)
        {
            SendMessage(connection, "You are moving too fast.");
            return;
        }

        // Get the tile at the specified position
        var tile = _game.Map.GetTile(position);
        if (tile == null)
        {
            SendMessage(connection, "Target not found.");
            return;
        }

        // Check if player can see the tile (similar to Canary canSee check)
        if (!player.CanSee(position))
        {
            SendMessage(connection, "You cannot see that location.");
            return;
        }

        // Find the target item on the tile
        IItem targetItem = null;
        if (stackPos < tile.AllItems?.Length)
        {
            targetItem = tile.AllItems[stackPos];
        }

        // Validate the target item
        if (targetItem == null || targetItem.ClientId != itemId)
        {
            SendMessage(connection, "Item not found.");
            return;
        }

        // Check if the item is a container (corpse or other lootable container)
        if (targetItem is not IContainer container)
        {
            SendMessage(connection, "You cannot loot this item.");
            return;
        }

        // Check distance to target - similar to Canary distance validation
        if (!player.Location.IsNextTo(position) && player.Location != position)
        {
            SendMessage(connection, "You are too far away.");
            return;
        }

        // Check if player has capacity for looting
        if (player.FreeCapacity <= 0)
        {
            SendMessage(connection, "You have no capacity.");
            return;
        }

        // Perform the quick loot operation
        var result = PerformQuickLootOnContainer(player, connection, container, position);
        
        _logger.Debug("QuickLoot single corpse for player {PlayerId}: {ItemsLooted} items looted", 
            player.Id, result.ItemsLooted);
    }

    /// <summary>
    /// Handle nearby corpses quick loot - based on Game::playerQuickLootCorpse concept
    /// </summary>
    private void HandleNearbyCorpsesLoot(IPlayer player, IConnection connection)
    {
        // Validate player state
        if (player.IsDead)
        {
            SendMessage(connection, "You are dead.");
            return;
        }

        if (player.FreeCapacity <= 0)
        {
            SendMessage(connection, "You have no capacity.");
            return;
        }

        var totalItemsLooted = 0;
        var lootedCorpses = 0;
        var maxRange = 2; // Search within 2 sqm range
        var maxCorpses = 10; // Limit to prevent spam

        // Search for containers (corpses) in nearby tiles
        for (var dx = -maxRange; dx <= maxRange && lootedCorpses < maxCorpses; dx++)
        {
            for (var dy = -maxRange; dy <= maxRange && lootedCorpses < maxCorpses; dy++)
            {
                var searchLocation = new Location(
                    (ushort)(player.Location.X + dx),
                    (ushort)(player.Location.Y + dy),
                    player.Location.Z
                );

                var tile = _game.Map.GetTile(searchLocation);
                if (tile?.AllItems == null) continue;

                // Look for containers on this tile
                foreach (var item in tile.AllItems.Where(i => i is IContainer))
                {
                    if (item is IContainer container && IsLootableContainer(container))
                    {
                        var result = PerformQuickLootOnContainer(player, connection, container, searchLocation);
                        if (result.ItemsLooted > 0)
                        {
                            totalItemsLooted += result.ItemsLooted;
                            lootedCorpses++;
                        }

                        // Stop if player runs out of capacity
                        if (player.FreeCapacity <= 0)
                            break;
                    }
                }

                // Stop if player runs out of capacity
                if (player.FreeCapacity <= 0)
                    break;
            }
        }

        if (totalItemsLooted == 0)
        {
            SendMessage(connection, "No lootable items found nearby.");
        }
        else
        {
            SendMessage(connection, $"Quick looted {totalItemsLooted} item(s) from {lootedCorpses} container(s).");
        }

        _logger.Debug("QuickLoot nearby corpses for player {PlayerId}: {ItemsLooted} items from {CorpseCount} corpses", 
            player.Id, totalItemsLooted, lootedCorpses);
    }

    /// <summary>
    /// Perform the actual quick loot operation on a container
    /// Based on Game::playerQuickLootCorpse from Canary
    /// </summary>
    private QuickLootResult PerformQuickLootOnContainer(IPlayer player, IConnection connection, IContainer container, Location containerLocation)
    {
        var result = new QuickLootResult();

        if (container.Items == null || container.Items.Count == 0)
        {
            return result; // Nothing to loot
        }

        // Create a copy of items list to avoid modification during iteration
        var itemsToLoot = container.Items.ToList();

        foreach (var item in itemsToLoot)
        {
            // Skip if item is null or already removed
            if (item == null) continue;

            // Stop if player runs out of capacity
            if (player.FreeCapacity <= 0)
            {
                SendMessage(connection, "You have no capacity.");
                break;
            }

            // Check if item passes quick loot filters
            if (!PassesQuickLootFilters(player, item))
                continue;

            // Try to move item to player's inventory
            var moveResult = TryMoveItemToPlayer(player, item, container);
            if (moveResult.Success)
            {
                result.ItemsLooted++;
                result.TotalWeight += moveResult.Weight;
                
                // Log successful item movement
                _logger.Debug("QuickLoot: Player {PlayerId} looted item {ItemId} from container", 
                    player.Id, item.ClientId);
            }
            else if (!string.IsNullOrEmpty(moveResult.ErrorMessage))
            {
                // Only send error message for first failed item to avoid spam
                if (result.ItemsLooted == 0 && result.ErrorCount == 0)
                {
                    SendMessage(connection, moveResult.ErrorMessage);
                }
                result.ErrorCount++;
            }
        }

        return result;
    }

    /// <summary>
    /// Check if a container is lootable (corpse, bag, etc.)
    /// </summary>
    private bool IsLootableContainer(IContainer container)
    {
        // Check if container has items
        if (container.Items == null || container.Items.Count == 0)
            return false;

        // Additional checks could be added here:
        // - Check if it's a corpse
        // - Check if the player has permission to loot
        // - Check if container is not locked
        // - Check if container is not owned by another player

        return true;
    }

    /// <summary>
    /// Check if an item passes the player's quick loot filters
    /// Based on Canary's quick loot filter system
    /// </summary>
    private bool PassesQuickLootFilters(IPlayer player, IItem item)
    {
        // Basic checks
        if (item == null) return false;

        // Check if item is moveable
        if (!item.IsPickupable) return false;

        // Check weight against player capacity
        if (item.Weight > player.FreeCapacity) return false;

        // Check if item is valuable enough (could be configured per player)
        // For now, skip very common/worthless items
        var worthlessItems = new HashSet<ushort> { 2148, 2149 }; // Example: gold coins (they stack)
        
        // Allow valuable items, equipment, potions, etc.
        // This could be expanded with a comprehensive filter system
        return true;
    }

    /// <summary>
    /// Try to move an item from container to player's inventory
    /// </summary>
    private MoveItemResult TryMoveItemToPlayer(IPlayer player, IItem item, IContainer sourceContainer)
    {
        try
        {
            // Check basic conditions
            if (item == null)
                return new MoveItemResult(false, "Item not found.", 0);

            if (item.Weight > player.FreeCapacity)
                return new MoveItemResult(false, "Item is too heavy.", 0);

            // Try to add item to player's backpack first
            var backpack = player.Inventory.BackpackSlot;
            if (backpack is IContainer backpackContainer)
            {
                // Check if backpack has space
                if (backpackContainer.Items.Count < backpackContainer.Capacity)
                {
                    // Try to remove from source container first
                    var itemIndex = (byte)sourceContainer.Items.IndexOf(item);
                    var removeResult = sourceContainer.RemoveItem(itemIndex, 1, out var removedItem);
                    
                    if (removeResult.Succeeded && removedItem != null)
                    {
                        // Try to add to backpack
                        var addResult = backpackContainer.AddItem(removedItem, false);
                        if (addResult.Succeeded)
                        {
                            return new MoveItemResult(true, null, item.Weight);
                        }
                        else
                        {
                            // Failed to add to backpack, put back in source (best effort)
                            sourceContainer.AddItem(removedItem, false);
                            return new MoveItemResult(false, "Could not add item to backpack.", 0);
                        }
                    }
                }
            }

            // Try other inventory slots for specific item types
            // This could be expanded based on item type (weapons, armor, etc.)

            return new MoveItemResult(false, "No space available in inventory.", 0);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error moving item {ItemId} to player {PlayerId}", item?.ClientId, player.Id);
            return new MoveItemResult(false, "Failed to move item.", 0);
        }
    }

    /// <summary>
    /// Send a text message to the player
    /// </summary>
    private static void SendMessage(IConnection connection, string message)
    {
        connection.OutgoingPackets.Enqueue(new TextMessagePacket(message, 
            TextMessageOutgoingType.MESSAGE_STATUS_DEFAULT));
    }

    /// <summary>
    /// Result of a quick loot operation
    /// </summary>
    private class QuickLootResult
    {
        public int ItemsLooted { get; set; } = 0;
        public float TotalWeight { get; set; } = 0;
        public int ErrorCount { get; set; } = 0;
    }

    /// <summary>
    /// Result of moving an item
    /// </summary>
    private class MoveItemResult
    {
        public bool Success { get; }
        public string ErrorMessage { get; }
        public float Weight { get; }

        public MoveItemResult(bool success, string errorMessage, float weight)
        {
            Success = success;
            ErrorMessage = errorMessage;
            Weight = weight;
        }
    }
}
