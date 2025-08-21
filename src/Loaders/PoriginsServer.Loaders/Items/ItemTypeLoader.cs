using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Items;
using Domain.Common.Item;
using PoriginsServer.Loaders.Items.Parsers;
using PoriginsServer.Loaders.OTB.Parsers;
using PoriginsServer.Loaders.OTB.Structure;
using PoriginsServer.Server.Configurations;
using PoriginsServer.Server.Helpers.Extensions;
using Serilog;

namespace PoriginsServer.Loaders.Items;

public class ItemTypeLoader
{
    private readonly ICoinTypeStore _coinTypeStore;

    private readonly IItemClientServerIdMapStore _itemClientServerIdMapStore;

    private readonly IItemTypeStore _itemTypeStore;
    private readonly ILogger _logger;
    private readonly ServerConfiguration _serverConfiguration;


    public ItemTypeLoader(
        ILogger logger,
        ServerConfiguration serverConfiguration,
        IItemTypeStore itemTypeStore,
        IItemClientServerIdMapStore itemClientServerIdMapStore,
        ICoinTypeStore coinTypeStore)
    {
        _logger = logger;
        _serverConfiguration = serverConfiguration;
        _itemTypeStore = itemTypeStore;
        _itemClientServerIdMapStore = itemClientServerIdMapStore;
        _coinTypeStore = coinTypeStore;
    }

    /// <summary>
    ///     Loads the OTB and XML files into a collection of ItemType objects
    /// </summary>
    public void Load()
    {
        _logger.Step("Loading items", "{n} items loaded", () =>
        {
            var basePath = $"{_serverConfiguration.Data}/items/";
            var itemTypes = LoadOtb(basePath);

            LoadItemsXml(basePath, itemTypes, _logger);

            foreach (var item in itemTypes.OrderBy(x => x.Key))
            {
                _itemTypeStore.AddOrUpdate(item.Key, item.Value);
                _itemClientServerIdMapStore.AddOrUpdate(item.Value.ClientId, item.Key);

                if (item.Value.Attributes.GetAttribute(ItemTypeAttribute.Type)
                        ?.Equals("coin", StringComparison.InvariantCultureIgnoreCase) ?? false)
                    _coinTypeStore.AddOrUpdate(item.Key, item.Value);
            }

            return new object[] { itemTypes.Count };
        });
    }

    private Dictionary<ushort, IItemType> LoadOtb(string basePath)
    {
        var fileStream = File.ReadAllBytes(Path.Combine(basePath, _serverConfiguration.OTB));

        var otbNode = OtbBinaryTreeBuilder.Deserialize(fileStream);
        var otb = new Otb(otbNode);

        var itemTypes = otb.ItemNodes.AsParallel().Select(ItemNodeParser.Parse).ToDictionary(x => x.ServerId);
        return itemTypes;
    }

    private static void LoadItemsXml(string basePath, IDictionary<ushort, IItemType> itemTypes, ILogger logger)
    {
        var itemMetadataList = ParseItemsXml(basePath);
        var itemTypeMetadataParser = new ItemTypeMetadataParser(itemTypes);

        foreach (var metadata in itemMetadataList)
        {
            if (metadata.Id.HasValue)
            {
                itemTypeMetadataParser.AddMetadata(metadata, metadata.Id.Value);
                continue;
            }

            if (metadata.Fromid == null)
            {
                logger.Warning("No item found");
                continue;
            }

            if (metadata.Toid == null)
            {
                logger.Warning($"fromid ({metadata.Fromid}) without toid");
                continue;
            }

            var id = metadata.Fromid.Value;
            while (id <= metadata.Toid) 
                itemTypeMetadataParser.AddMetadata(metadata, id++);
        }
    }

    private static List<ItemTypeMetadata> ParseItemsXml(string basePath)
    {
        var xmlFilePath = Path.Combine(basePath, "items.xml");
        var itemMetadataList = new List<ItemTypeMetadata>();

        var xmlDoc = new XmlDocument();
        xmlDoc.Load(xmlFilePath);

        var itemNodes = xmlDoc.SelectNodes("//item");
        if (itemNodes == null) return itemMetadataList;

        foreach (XmlNode itemNode in itemNodes)
        {
            var metadata = ParseItemNode(itemNode);
            if (metadata.HasValue)
                itemMetadataList.Add(metadata.Value);
        }

        return itemMetadataList;
    }

    private static ItemTypeMetadata? ParseItemNode(XmlNode itemNode)
    {
        var attributes = itemNode.Attributes;
        if (attributes?["id"] == null) return null;

        var metadata = new ItemTypeMetadata();

        // Parse ID (support both single id and fromid/toid range)
        if (ushort.TryParse(attributes["id"]?.Value, out var id))
        {
            metadata.Id = id;
        }
        else if (attributes["fromid"] != null && attributes["toid"] != null)
        {
            if (ushort.TryParse(attributes["fromid"]?.Value, out var fromId))
                metadata.Fromid = fromId;
            if (ushort.TryParse(attributes["toid"]?.Value, out var toId))
                metadata.Toid = toId;
        }

        // Parse basic attributes
        metadata.Name = attributes["name"]?.Value;
        metadata.Article = attributes["article"]?.Value;

        // Parse child attributes
        var attributesList = new List<ItemTypeMetadata.Attribute>();
        var onUseEvents = new List<ItemTypeMetadata.Attribute>();
        var flags = new List<string>();
        var requirements = new List<ItemTypeMetadata.Requirement>();

        foreach (XmlNode childNode in itemNode.ChildNodes)
        {
            if (childNode.Name == "attribute")
            {
                var attr = ParseAttributeNode(childNode);
                if (attr.HasValue)
                {
                    var attrValue = attr.Value;
                    
                    // Handle special cases
                    if (attrValue.Key == "script" && attrValue.Value?.ToString() == "moveevent")
                    {
                        onUseEvents.Add(attrValue);
                    }
                    else
                    {
                        attributesList.Add(attrValue);
                    }
                }
            }
            else if (childNode.Name == "flag")
            {
                var flagName = childNode.Attributes?["name"]?.Value;
                if (!string.IsNullOrEmpty(flagName))
                    flags.Add(flagName);
            }
        }

        metadata.Attributes = attributesList;
        metadata.OnUseEvent = onUseEvents;
        metadata.Flags = flags.ToArray();
        metadata.Requirements = requirements.ToArray();

        return metadata;
    }

    private static ItemTypeMetadata.Attribute? ParseAttributeNode(XmlNode attributeNode)
    {
        var attributes = attributeNode.Attributes;
        var key = attributes?["key"]?.Value;
        var value = attributes?["value"]?.Value;

        if (string.IsNullOrEmpty(key)) return null;

        var attr = new ItemTypeMetadata.Attribute
        {
            Key = key,
            Value = ParseAttributeValue(value)
        };

        // Parse nested attributes
        var nestedAttributes = new List<ItemTypeMetadata.Attribute>();
        foreach (XmlNode childNode in attributeNode.ChildNodes)
        {
            if (childNode.Name == "attribute")
            {
                var nestedAttr = ParseAttributeNode(childNode);
                if (nestedAttr.HasValue)
                    nestedAttributes.Add(nestedAttr.Value);
            }
        }

        if (nestedAttributes.Any())
            attr.Attributes = nestedAttributes;

        return attr;
    }

    private static dynamic ParseAttributeValue(string value)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        // Try to parse as number
        if (int.TryParse(value, out var intValue))
            return intValue;

        if (double.TryParse(value, out var doubleValue))
            return doubleValue;

        // Try to parse as boolean
        if (bool.TryParse(value, out var boolValue))
            return boolValue;

        // Return as string
        return value;
    }
}