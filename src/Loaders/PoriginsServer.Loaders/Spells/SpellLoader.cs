using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Json;
using System.Xml;
using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Spells;
using Domain.Spells;
using Domain.Spells.Entities;
using PoriginsServer.Loaders.Extensions;
using PoriginsServer.Server.Configurations;
using PoriginsServer.Server.Helpers.Extensions;
using Serilog;

namespace PoriginsServer.Loaders.Spells;

public class SpellLoader(
    ServerConfiguration serverConfiguration,
    IVocationStore vocationStore,
    SpellListManager spellListManager,
    ILogger logger)
{
    public void Load()
    {
        LoadSpells();
    }

    private void LoadSpells()
    {
        logger.Step("Loading spells...", "{n} spells loaded", () =>
        {
            var path = Path.Combine(serverConfiguration.Data, "spells", "spells.xml");
            var xmlDoc = new XmlDocument();
            xmlDoc.Load(path);
            
            var spellNodes = xmlDoc.SelectNodes("//instant");
            var spells = new List<IDictionary<string, string>>();
            
            foreach (XmlNode spellNode in spellNodes)
            {
                var spell = new Dictionary<string, string>();
                
                foreach (XmlAttribute attr in spellNode.Attributes)
                {
                    spell[attr.Name] = attr.Value;
                }
                
                spells.Add(spell);
            }
            
            var types = ScriptSearch.All
                .Where(x => typeof(ISpell).IsAssignableFrom(x) && !x.IsAbstract && !x.IsInterface).ToList();

            foreach (var spellType in types)
            {
                if (spellType is null) continue;

                var spell = spells.FirstOrDefault(x => 
                    spellType.Name.Equals(x.TryGetValue("script", out var scriptValue) ? scriptValue.Replace("moves/", "").Replace(".lua", "").Replace("/", "") : "", 
                    StringComparison.InvariantCultureIgnoreCase));
                //if (spell is null) continue;

                if (CreateSpell(spellType) is not BaseSpell spellInstance) continue;

                if (spellInstance.IsEnabled is false) continue;

                spellInstance.Name ??= spell?.TryGetValue("name", out var nameValue) == true ? nameValue : spellType.Name;

                spellInstance.Cooldown = spellInstance.Cooldown > 0
                    ? spellInstance.Cooldown
                    : uint.Parse(spell?.TryGetValue("cooldown", out var cooldownValue) == true ? cooldownValue : "0");

                spellInstance.ManaConsumption = spellInstance.ManaConsumption > 0
                    ? spellInstance.ManaConsumption
                    : ushort.Parse(spell?.TryGetValue("mana", out var manaValue) == true ? manaValue : "0");

                spellInstance.MinLevel = spellInstance.MinLevel > 0
                    ? spellInstance.MinLevel
                    : ushort.Parse(spell?.TryGetValue("level", out var levelValue) == true ? levelValue : "0");

                spellInstance.VocationIds = (spellInstance.Vocations?.Length ?? 0) > 0
                    ? LoadVocations(spellInstance.Vocations)
                    : LoadVocations(spell);

                spellInstance.Words ??= spell?.TryGetValue("words", out var wordsValue) == true ? wordsValue : "";
                if (!string.IsNullOrEmpty(spellInstance.Words))
                {
                    spellListManager.Add(spellInstance.Words, spellInstance);
                }
            }

            return [spells.Count];
        });
    }

    private byte[] LoadVocations(IDictionary<string, string> spell)
    {
        if (spell == null || !spell.ContainsKey("vocations")) return null;

        var vocationsString = spell["vocations"];
        if (string.IsNullOrEmpty(vocationsString)) return null;

        return vocationsString.Split(',')
            .Select(vocationStr =>
            {
                vocationStr = vocationStr.Trim();
                
                if (byte.TryParse(vocationStr, out var vocation))
                    return vocation;

                return vocationStore.All.FirstOrDefault(x =>
                    x.Name.Replace(" ", string.Empty)
                        .Equals(vocationStr.Replace(" ", string.Empty),
                            StringComparison.InvariantCultureIgnoreCase))?.VocationType ?? 0;
            })
            .ToArray();
    }

    private byte[] LoadVocations(string[] vocations)
    {
        if (vocations == null || vocations.Length == 0) return [];

        // Create a lookup dictionary for faster searching
        var vocationLookup = vocationStore.All.ToDictionary(
            x => x.Name.Replace(" ", string.Empty),
            x => x.VocationType,
            StringComparer.InvariantCultureIgnoreCase
        );

        return vocations.Select(vocation =>
        {
            var normalizedVocation = vocation.Replace(" ", string.Empty);
            return vocationLookup.TryGetValue(normalizedVocation, out var vocationType)
                ? vocationType
                : (byte)0;
        }).ToArray();
    }

    private static object CreateSpell(Type type)
    {
        var constructorExpression = Expression.New(type);
        var lambdaExpression = Expression.Lambda<Func<object>>(constructorExpression);
        var createHeadersFunc = lambdaExpression.Compile();
        return createHeadersFunc();
    }
}