using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.DataStores;
using PoriginsServer.Server.Configurations;
using PoriginsServer.Server.Helpers.Extensions;
using Serilog;

namespace PoriginsServer.Loaders.Monsters;

public class XmlMonsterLoader(
    IMonsterTypeStore monsterTypeStore,
    ILogger logger,
    ServerConfiguration serverConfiguration,
    XmlMonsterConverter monsterConverter)
{
    public void Load()
    {
        logger.Step("Loading monsters from XML...", "{n} monsters loaded", () =>
        {
            var monsters = GetMonsterDataListFromXml().ToList();

            monsterTypeStore.AddOrUpdateRange(monsters);
            return [monsters.Count];
        });
    }

    private IEnumerable<(string, IMonsterType)> GetMonsterDataListFromXml()
    {
        var basePath = $"{serverConfiguration.Data}/monster";
        var monstersXmlPath = Path.Combine(basePath, "monsters.xml");

        if (!File.Exists(monstersXmlPath))
        {
            logger.Warning("monsters.xml not found at {Path}", monstersXmlPath);
            return Enumerable.Empty<(string, IMonsterType)>();
        }

        var monstersDoc = XDocument.Load(monstersXmlPath);
        var monsters = new List<(string, IMonsterType)>();

        foreach (var monsterElement in monstersDoc.Root?.Elements("monster") ?? Enumerable.Empty<XElement>())
        {
            var name = monsterElement.Attribute("name")?.Value;
            var file = monsterElement.Attribute("file")?.Value;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(file))
                continue;

            var monsterFilePath = Path.Combine(basePath, file);
            if (!File.Exists(monsterFilePath))
            {
                logger.Warning("Monster file not found: {Path}", monsterFilePath);
                continue;
            }

            try
            {
                var monsterType = ConvertMonsterFromXml(monsterFilePath, name);
                if (monsterType != null)
                {
                    monsters.Add((name, monsterType));
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Error loading monster {Name} from {File}", name, file);
            }
        }

        return monsters;
    }

    private IMonsterType ConvertMonsterFromXml(string filePath, string monsterName)
    {
        var monsterDoc = XDocument.Load(filePath);
        var monsterElement = monsterDoc.Root;

        if (monsterElement?.Name != "monster")
        {
            logger.Warning("Invalid monster XML structure in {Path}", filePath);
            return null;
        }

        return monsterConverter.Convert(monsterElement, monsterName);
    }
}
