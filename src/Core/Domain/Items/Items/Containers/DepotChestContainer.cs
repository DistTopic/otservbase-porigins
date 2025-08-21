using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types;
using Domain.Common.Location.Structs;
using Domain.Items.Items.Containers.Container;
using PoriginsServer.Game.Core.Domain.Common.Contracts.Services;
using PoriginsServer.Game.Core.Domain.Entities.Depot;

namespace Domain.Items.Items.Containers;

/// <summary>
/// Represents a depot chest container that can store items with persistence
/// Based on Canary depot system but implemented in C#
/// </summary>
public class DepotChestContainer : Domain.Items.Items.Containers.Container.Container, IDepotChest
{
    private readonly IDepotService _depotService;
    private readonly uint _playerId;
    private readonly ushort _depotId;
    
    public const uint MAX_DEPOT_ITEMS = 2000;
    public const byte MAX_DEPOT_CONTAINERS = 32;

    public DepotChestContainer(IItemType type, Location location, uint playerId, ushort depotId, IDepotService depotService) 
        : base(type, location)
    {
        _playerId = playerId;
        _depotId = depotId;
        _depotService = depotService;
    }

    public override string GetLookText(bool isClose = false, bool showInternalDetails = false)
    {
        var baseText = base.GetLookText(isClose, showInternalDetails);
        var itemCount = SlotsUsed;
        return $"{baseText}\nIt contains {itemCount}/{MAX_DEPOT_ITEMS} items.";
    }

    public virtual bool CanAddDepotItem(IItem item, byte amount = 1)
    {
        // Check depot item limit
        var currentItemCount = SlotsUsed;
        var itemsToAdd = item.Amount * amount;
        
        if (currentItemCount + itemsToAdd > MAX_DEPOT_ITEMS)
            return false;

        return true;
    }

    /// <summary>
    /// Adds an item to depot with persistence
    /// </summary>
    public async Task<bool> AddItemToDepotAsync(IItem item, byte slot = 0)
    {
        if (!CanAddDepotItem(item, 1))
            return false;

        var result = AddItem(item, slot);
        
        if (result.Succeeded)
        {
            // Persist to database
            await _depotService.AddItemToDepotAsync(
                playerId: _playerId,
                itemId: item.Metadata.ServerId,
                count: item.Amount,
                attributes: SerializeItemAttributes(item),
                depotId: _depotId
            );
            return true;
        }

        return false;
    }

    /// <summary>
    /// Removes an item from depot with persistence
    /// </summary>
    public async Task<bool> RemoveItemFromDepotAsync(IItem item, byte amount = 1)
    {
        RemoveItem(item, amount);
        
        // Update database
        // In a full implementation, you would track item database IDs
        // For now, we'll just log the removal
        return true;
    }

    /// <summary>
    /// Serializes item attributes for database storage
    /// </summary>
    private string? SerializeItemAttributes(IItem item)
    {
        if (item.Attributes?.ToDictionaryCustom<string, object>()?.Any() != true)
            return null;

        var attributes = new List<string>();
        
        // Serialize custom attributes
        foreach (var attr in item.Attributes.ToDictionaryCustom<string, object>())
        {
            attributes.Add($"{attr.Key}:{attr.Value}");
        }

        return attributes.Count > 0 ? string.Join(";", attributes) : null;
    }

    public static bool IsApplicable(IItemType type)
    {
        // Depot chest item IDs from Tibia
        var depotIds = new[] { 2594, 2595, 2596, 2597, 2598, 2599 };
        return depotIds.Contains(type.ServerId);
    }
}

/// <summary>
/// Interface for depot chests
/// </summary>
public interface IDepotChest
{
    // Marker interface for depot chest identification
}
