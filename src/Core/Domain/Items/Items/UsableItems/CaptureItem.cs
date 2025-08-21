using System;
using System.Collections.Generic;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types;
using Domain.Common.Contracts.Items.Types.Usable;
using Domain.Common.Helpers;
using Domain.Common.Item;
using Domain.Common.Location.Structs;
using Domain.Common.Services;
using Domain.Items.Bases;

namespace Domain.Items.Items.UsableItems;

public class CaptureItem : BaseItem, IUsableOnCreature
{
    public CaptureItem(IItemType type, Location location, IDictionary<ItemTypeAttribute, IConvertible> attributes) :
        base(type, location)
    {
    }

    public float ChanceMultiplier
    {
        get
        {
            var value = Metadata.Attributes.GetAttribute(ItemTypeAttribute.ChanceMultiplier);
            if (value is string s && float.TryParse(s, out var result)) return result;
            return 1.0f;
        }
    }

    public void Use(IPlayer usedBy, ICreature creature)
    {
        if (creature is not IMonster monster) return;

        // Calculate capture chance based on monster's catchChance and ball's chanceMultiplier
        var baseCatchChance = monster.CatchChance ?? 0.0f;
        var captureChance = baseCatchChance * ChanceMultiplier;

        // Master Ball with 10.0x multiplier should have very high success rate
        var random = GameRandom.Random.NextSingle();
        var success = random < Math.Min(captureChance, 0.95f); // Cap at 95% to maintain some challenge

        if (success)
        {
            // Successful capture - for now just consume the ball
            // TODO: Implement proper creature removal and capture mechanics
        }

        // Consume the capture ball
        if (Parent is IContainer container)
        {
            container.RemoveItem(this, 1, 1, out var removedThing);
        }
    }

    public static bool IsApplicable(IItemType type) =>
        type.Attributes.HasAttribute(ItemTypeAttribute.ChanceMultiplier);
}
