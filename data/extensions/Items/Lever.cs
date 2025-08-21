using System;
using System.Collections.Generic;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Item;
using Domain.Common.Location.Structs;
using Domain.Items.Bases;
using Domain.Items.Factories;
using Domain.World.Map;
using Domain.World.Models.Tiles;

namespace PoriginsServer.Extensions.Items;

public class Lever : BaseItem
{
    public Lever(IItemType metadata, Location location, IDictionary<ItemTypeAttribute, IConvertible> attributes) : base(
        metadata, location)
    {
    }

    public override void Use(IPlayer usedBy)
    {
        SwitchLever();
    }

    public void SwitchLever()
    {
        if (Map.Instance[Location] is not DynamicTile dynamicTile) return;

        var newLeverId = (ushort)(Metadata.ServerId == 1946 ? 1945 : 1946);
        var newLever = ItemFactory.Instance.Create(newLeverId, Location,
            Metadata.Attributes.ToDictionary<ItemTypeAttribute, IConvertible>());

        dynamicTile.RemoveItem(this, 1, out _);
        dynamicTile.AddItem(newLever);
    }
}