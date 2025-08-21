using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PoriginsServer.Data.Contexts;
using PoriginsServer.Data.Entities;
using PoriginsServer.Data.Extensions;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Helpers;
using Domain.Creatures.Player.Inventory;

namespace PoriginsServer.Data.Repositories.Player;

internal static class InventoryManager
{
    public static async Task SaveBackpack(IPlayer player, NeoContext neoContext)
    {
        if (Guard.AnyNull(player, player.Inventory?.BackpackSlot)) return;

        if (player.Inventory?.BackpackSlot?.Items?.Count == 0) return;

        neoContext.PlayerItems.RemoveRange(neoContext.PlayerItems.Where(x => x.PlayerId == player.Id));
        
        await ContainerManager.Save<PlayerItemEntity>(player, player.Inventory?.BackpackSlot, neoContext);
    }

    public static async Task SavePlayerInventory(IPlayer player, NeoContext neoContext)
    {
        var playerInventory = await neoContext
            .PlayerInventoryItems
            .Where(x => x.PlayerId == player.Id)
            .ToDictionaryAsync(x => x.SlotId);

        foreach (var slot in new[]
                 {
                     Slot.Necklace, Slot.Head, Slot.Backpack, Slot.Left, Slot.Body, Slot.Right, Slot.Ring, Slot.Legs,
                     Slot.Ammo, Slot.Feet, Slot.Purse, Slot.Info // Protocol 1098 extended slots
                 })
        {
            var item = player.Inventory[slot];

            if (playerInventory.TryGetValue((int)slot, out var playerInventoryItemEntity))
            {
                playerInventoryItemEntity.ServerId = item?.Metadata?.ServerId ?? 0;
                playerInventoryItemEntity.Amount = item?.Amount ?? 0;
                playerInventoryItemEntity.PlayerId = (int)player.Id;
                playerInventoryItemEntity.SlotId = (int)slot;
                playerInventoryItemEntity.Attributes = item.ExtractAllAttributes();

                neoContext.PlayerInventoryItems.Update(playerInventoryItemEntity);
                continue;
            }

            await neoContext.PlayerInventoryItems.AddAsync(new PlayerInventoryItemEntity
            {
                Amount = item?.Amount ?? 0,
                PlayerId = (int)player.Id,
                SlotId = (int)slot,
                ServerId = item?.Metadata?.ServerId ?? 0,
                Attributes = item.ExtractAllAttributes()
            });
        }
    }
}