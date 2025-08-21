using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Common.Contracts.DataStores;
using Domain.Creatures.Monster.Loot;
using Domain.Creatures.Monster;

namespace PoriginsServer.Loaders.Monsters.Converters;

public static class MonsterLootConverter
{
    public static Loot Convert(List<MonsterLoot> xmlLoot, IItemTypeStore itemTypeStore)
    {
        // Loot desativado temporariamente - sempre retorna loot vazio
        return new Loot([]);
        
        // TODO: Implementar loot system quando necessário
        /*
        if (xmlLoot is null || !xmlLoot.Any()) return new Loot([]);

        var items = new List<LootItem>();

        foreach (var item in xmlLoot) 
        {
            var lootItem = ConvertToLootItem(item, itemTypeStore);
            if (lootItem != null)
                items.Add(lootItem);
        }

        return new Loot(items.ToArray());
        */
    }

    private static LootItem ConvertToLootItem(MonsterLoot xmlLoot, IItemTypeStore itemTypeStore)
    {
        // Find item by name in the item store
        var itemType = itemTypeStore.All.FirstOrDefault(x => 
            string.Equals(x.Name, xmlLoot.ItemName, System.StringComparison.OrdinalIgnoreCase));
        
        if (itemType == null)
        {
            // Log warning or handle missing item
            return null;
        }

        var amount = xmlLoot.CountMax > 0 ? (byte)xmlLoot.CountMax : (byte)1;
        var chance = xmlLoot.Chance > 0 ? (uint)xmlLoot.Chance : 100u;

        return new LootItem(itemType, amount, chance, []);
    }
}
