using System.Collections.Generic;
using System.Linq;
using System;
using Domain.Common.Contracts.Items;
using Domain.Common.Item;
using Domain.Items;
using PoriginsServer.Loaders.Extensions;
using PoriginsServer.Loaders.OTB.Parsers;

namespace PoriginsServer.Loaders.Items.Parsers;

public class ItemTypeMetadataParser
{
    private readonly IDictionary<ushort, IItemType> itemTypes;

    public ItemTypeMetadataParser(IDictionary<ushort, IItemType> itemTypes)
    {
        this.itemTypes = itemTypes;
    }

    /// <summary>
    ///     Parses ItemNode object to IItemType
    /// </summary>
    /// <returns></returns>
    public void AddMetadata(ItemTypeMetadata metadata, ushort itemTypeId)
    {
        var id = itemTypeId;

        if (id is > 30000 and < 30100) id -= 30000;

        if (!itemTypes.TryGetValue(id, out var itemType)) return;

        itemType.SetName(metadata.Name);
        itemType.SetArticle(metadata.Article);
        itemType.SetPlural(metadata.Plural);

        if (metadata.Flags != null)
            foreach (var flagName in metadata.Flags)
            {
                if (!ItemAttributeTranslation.TranslateFlagName(flagName, out var flag)) continue;
                itemType.Flags.Add(flag);
            }

        if (metadata.Attributes == null)
        {
            itemType.SetGroupIfNone();
            return;
        }

        SetAttributes(metadata.Attributes, itemType.Attributes);

        if (metadata.OnUseEvent == null)
        {
            itemType.SetGroupIfNone();
            return;
        }

        foreach (var attribute in metadata.OnUseEvent)
        {
            var itemAttribute = ItemAttributeTranslation.Translate(attribute.Key, out _);
            itemType.SetOnUse();

            var value = ParseDynamicValue(attribute.Value);

            if (itemAttribute == ItemTypeAttribute.None)
                itemType.OnUse.SetCustomAttribute(attribute.Key, value);
            else
                itemType.OnUse.SetAttribute(itemAttribute, value);
        }

        itemType.SetGroupIfNone();
    }

    private static void SetAttributes(IEnumerable<ItemTypeMetadata.Attribute> metaAttributes,
        ItemTypeAttributeList attributes)
    {
        foreach (var attribute in metaAttributes)
        {
            var itemAttribute = ItemAttributeTranslation.Translate(attribute.Key, out _);

            var originalValue = ParseDynamicValue(attribute.Value);

            var value = itemAttribute == ItemTypeAttribute.Weight
                ? ConvertWeight(originalValue)
                : originalValue;

            if (attribute.Attributes == null || !attribute.Attributes.Any())
            {
                if (IsArrayValue(attribute.Value))
                {
                    var arrayValues = value;

                    if (itemAttribute == ItemTypeAttribute.None)
                        attributes.SetCustomAttribute(attribute.Key, values: arrayValues);
                    else
                        attributes.SetAttribute(itemAttribute, values: arrayValues);
                }
                else
                {
                    if (itemAttribute == ItemTypeAttribute.None)
                        attributes.SetCustomAttribute(attribute.Key, value);
                    else
                        attributes.SetAttribute(itemAttribute, value);
                }
            }
            else
            {
                var innerAttributes = new ItemTypeAttributeList();
                SetAttributes(attribute.Attributes, innerAttributes);

                if (itemAttribute == ItemTypeAttribute.None)
                    attributes.SetCustomAttribute(attribute.Key, value, innerAttributes);
                else
                    attributes.SetAttribute(itemAttribute, value, innerAttributes);
            }
        }
    }

    /// <summary>
    /// Parses attribute value from XML dynamic format
    /// </summary>
    private static dynamic ParseDynamicValue(dynamic value)
    {
        if (value == null)
            return null;

        // If it's already a parsed type, return as is
        if (value is int || value is double || value is bool || value is float)
            return value;

        // If it's a string, try to parse it
        if (value is string stringValue)
        {
            if (string.IsNullOrEmpty(stringValue))
                return null;

            // Try to parse as integer
            if (int.TryParse(stringValue, out var intValue))
                return intValue;

            // Try to parse as double
            if (double.TryParse(stringValue, out var doubleValue))
                return doubleValue;

            // Try to parse as boolean
            if (bool.TryParse(stringValue, out var boolValue))
                return boolValue;

            // Return as string if no other type matches
            return stringValue;
        }

        // Return the value as is if it's not a string
        return value;
    }

    /// <summary>
    /// Converts weight value for XML format (assuming weight is already in correct units)
    /// </summary>
    private static float ConvertWeight(dynamic originalValue)
    {
        if (originalValue is int intWeight)
            return intWeight / 100f;
        if (originalValue is double doubleWeight)
            return (float)(doubleWeight / 100f);
        if (originalValue is string stringWeight && int.TryParse(stringWeight, out var parsedWeight))
            return parsedWeight / 100f;
        
        return 0f;
    }

    /// <summary>
    /// Checks if the value represents an array (currently simplified for XML)
    /// </summary>
    private static bool IsArrayValue(dynamic value)
    {
        // For XML, we'll consider comma-separated values as arrays
        // This is a simplification - in a real implementation you might want more sophisticated array detection
        if (value is string stringValue)
            return !string.IsNullOrEmpty(stringValue) && stringValue.Contains(',');
        
        return false;
    }
}