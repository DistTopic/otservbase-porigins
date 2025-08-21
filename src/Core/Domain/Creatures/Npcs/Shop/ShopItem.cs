using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;

namespace Domain.Creatures.Npcs.Shop;

public record ShopItem(IItemType Item, uint BuyPrice, uint SellPrice, string CustomName = null) : IShopItem
{
}