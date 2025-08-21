using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using PoriginsServer.Networking.Packets.Outgoing;
using PoriginsServer.Server.Common.Contracts;
using System;

namespace PoriginsServer.Server.Events.Player;

public class PlayerLookedAtEventHandler(IGameServer game)
{
    public void Execute(IPlayer player, IThing thing, bool isClose)
    {
        try
        {
            if (game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection) is false) 
            {
                return;
            }

            var text = thing.GetLookText(isClose, player.CanSeeInspectionDetails);
            
            // Check if it's a pokeball and enhance the description
            if (thing is IItem item)
            {
                var serverId = item.Metadata.ServerId;
                
                // Master Ball IDs: 2389 (empty), 2390 (used), 2391 (active)
                if (serverId == 2389 || serverId == 2390 || serverId == 2391)
                {
                    text = GetPokemonDescription(item, player, text);
                }
            }
            else if (thing is ICreature creature)
            {
                // Check if it's a Pokemon creature (summoned)
                text = GetPokemonCreatureDescription(creature, player, text);
            }

            connection.OutgoingPackets.Enqueue(new TextMessagePacket(text, TextMessageOutgoingType.Description));
            connection.Send();
        }
        catch (Exception ex)
        {
        }
    }
    
    private string GetPokemonDescription(IItem item, IPlayer player, string defaultText)
    {
        try
        {
            // Try to get Pokemon attributes with proper type conversion
            string pokemonName = null;
            string pokemonLevel = null;
            string pokemonNature = null;
            string pokemonAbility = null;
            string pokemonShiny = null;
            string owner = null;
            
            // Get attributes with type conversion
            if (item.Attributes.TryGetCustomAttribute<string>("pokemonName", out var nameStr))
                pokemonName = nameStr;
            if (item.Attributes.TryGetCustomAttribute<int>("pokemonLevel", out var levelInt))
                pokemonLevel = levelInt.ToString();
            if (item.Attributes.TryGetCustomAttribute<string>("pokemonNature", out var natureStr))
                pokemonNature = natureStr;
            if (item.Attributes.TryGetCustomAttribute<string>("pokemonAbility", out var abilityStr))
                pokemonAbility = abilityStr;
            if (item.Attributes.TryGetCustomAttribute<bool>("pokemonShiny", out var shinyBool))
                pokemonShiny = shinyBool.ToString().ToLower();
            else if (item.Attributes.TryGetCustomAttribute<string>("pokemonShiny", out var shinyStr))
                pokemonShiny = shinyStr;
            if (item.Attributes.TryGetCustomAttribute<string>("owner", out var ownerStr))
                owner = ownerStr;
            
            if (!string.IsNullOrEmpty(pokemonName) && !string.IsNullOrEmpty(pokemonLevel))
            {
                var level = int.TryParse(pokemonLevel, out var lvl) ? lvl : 1;
                var shinyText = pokemonShiny == "true" ? " ✨" : "";
                var isOwner = owner == player.Name;
                
                // Check if Pokemon is active (outside pokeball) - ServerId 2391 means active/discharged
                var pokemonStatus = item.Metadata.ServerId == 2391 ? "discharged" : "filled";
                var ballDescription = $"You see a {pokemonStatus} master ball.";
                
                // Get IVs and additional Pokemon data
                var ivHP = 0;
                var ivAttack = 0;
                var ivDefense = 0;
                var ivSpecialAttack = 0;
                var ivSpecialDefense = 0;
                var ivSpeed = 0;
                var perfection = 0.0;
                
                item.Attributes.TryGetCustomAttribute<int>("pokemonIVHP", out ivHP);
                item.Attributes.TryGetCustomAttribute<int>("pokemonIVAttack", out ivAttack);
                item.Attributes.TryGetCustomAttribute<int>("pokemonIVDefense", out ivDefense);
                item.Attributes.TryGetCustomAttribute<int>("pokemonIVSpecialAttack", out ivSpecialAttack);
                item.Attributes.TryGetCustomAttribute<int>("pokemonIVSpecialDefense", out ivSpecialDefense);
                item.Attributes.TryGetCustomAttribute<int>("pokemonIVSpeed", out ivSpeed);
                item.Attributes.TryGetCustomAttribute<double>("pokemonPerfection", out perfection);
                
                if (isOwner)
                {
                    // Detailed description for owner
                    return $"{ballDescription}\n" +
                           $"It contains a {pokemonName} [{level}]{shinyText}.\n" +
                           $"Ability: {pokemonAbility ?? "Unknown"}\n" +
                           $"Nature: {pokemonNature ?? "Unknown"}\n" +
                           $"IV: HP:{ivHP} ATK:{ivAttack} DEF:{ivDefense} SP.ATK:{ivSpecialAttack} SP.DEF:{ivSpecialDefense} SPD:{ivSpeed}\n" +
                           $"EV: 0/0/0/0/0/0 (not implemented yet)\n" +
                           $"Perfection: {perfection:F1}%";
                }
                else
                {
                    // Simple description for others
                    return $"{ballDescription}\n" +
                           $"It contains a {pokemonName} [{level}]{shinyText}.\n" +
                           $"Ability: {pokemonAbility ?? "Unknown"}\n" +
                           $"Nature: {pokemonNature ?? "Unknown"}";
                }
            }
        }
        catch (Exception ex)
        {
        }
        
        return defaultText;
    }
    
    private string GetPokemonCreatureDescription(ICreature creature, IPlayer player, string defaultText)
    {
        try
        {
            // Check if this creature is a summoned Pokemon
            if (creature is ISummon summon)
            {
                // Get the master/owner of this summon
                var master = summon.Master;
                if (master != null)
                {
                    // Extract Pokemon name and level from the default text
                    // Format: "You see a bulbasaur [18] (Grass/Poison Type)."
                    var lines = defaultText.Split('\n');
                    if (lines.Length > 0)
                    {
                        var firstLine = lines[0];
                        
                        // Look for pattern "You see a [pokemon] [level]"
                        if (firstLine.Contains("You see a ") && firstLine.Contains("[") && firstLine.Contains("]"))
                        {
                            // Extract everything between "You see a " and " ("
                            var startIndex = firstLine.IndexOf("You see a ") + "You see a ".Length;
                            var endIndex = firstLine.IndexOf(" (");
                            if (endIndex == -1) endIndex = firstLine.Length - 1; // If no " (" found, go to end
                            
                            if (startIndex < endIndex)
                            {
                                var pokemonPart = firstLine.Substring(startIndex, endIndex - startIndex).Trim('.');
                                return $"You see a {pokemonPart}, it belongs to {master.Name}.";
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
        
        return defaultText;
    }
}