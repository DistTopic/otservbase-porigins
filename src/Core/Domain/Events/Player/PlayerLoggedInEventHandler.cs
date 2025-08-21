using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types;
using Domain.Items.Factories;
using Domain.Chat;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Events.Player;

public class PlayerLoggedInEventHandler
{
    public static void HandlePlayerLoggedIn(IPlayer player)
    {
        try
        {
            CheckAndFixOrphanedPokeballs(player);
        }
        catch (Exception ex)
        {
            var logger = Log.ForContext<PlayerLoggedInEventHandler>();
            logger.Error(ex, "Exception in PlayerLoggedInEventHandler for player {PlayerName}", player?.Name ?? "Unknown");
        }
    }
    
    private static void CheckAndFixOrphanedPokeballs(IPlayer player)
    {
        var orphanedCount = 0;
        
        if (player.Inventory?.BackpackSlot != null)
            orphanedCount += ScanAndFixOrphanedPokeballs(player, player.Inventory.BackpackSlot);
        
        if (orphanedCount > 0)
            player.Say($"Fixed {orphanedCount} pokeball(s) that were in an inconsistent state.", SpeechType.MonsterSay);
    }
    
    private static int ScanAndFixOrphanedPokeballs(IPlayer player, IContainer container)
    {
        int fixedCount = 0;
        
        try
        {
            var itemsToFix = new List<(IItem item, string creatureName)>();
            
            foreach (var item in container.Items.ToList()) // ToList para evitar modificação durante iteração
            {
                // Verificar se é uma pokeball usada (ID 2391)
                if (item.ServerId == 2391)
                {
                    var capturedCreature = item.Attributes.GetCustomAttribute("CapturedCreature")?.ToString();
                    
                    if (!string.IsNullOrEmpty(capturedCreature))
                    {
                        // Clean the creature name for comparison
                        string cleanCreatureName = CleanCreatureName(capturedCreature);
                        
                        // Verificar se o Pokemon correspondente existe no mundo
                        var pokemonExists = player.Summons
                            .Any(s => CleanCreatureName(s.Name).Equals(cleanCreatureName, StringComparison.OrdinalIgnoreCase));
                        
                        if (!pokemonExists)
                        {
                            itemsToFix.Add((item, capturedCreature));
                        }
                    }
                }
            }
            
            // Corrigir pokeballs órfãs
            foreach (var (item, creatureName) in itemsToFix)
            {
                if (FixOrphanedPokeball(player, container, item, creatureName))
                {
                    fixedCount++;
                }
            }
        }
        catch (Exception ex)
        {
        }
        
        return fixedCount;
    }
    
    private static bool FixOrphanedPokeball(IPlayer player, IContainer container, IItem orphanedPokeball, string creatureName)
    {
        
        try
        {
            // Get existing PokemonId if it exists
            var pokemonId = orphanedPokeball.Attributes?.GetCustomAttribute("PokemonId")?.ToString();
            
            // Create attributes dictionary with both CapturedCreature and PokemonId
            var attributes = new Dictionary<string, IConvertible> { { "CapturedCreature", creatureName } };
            if (!string.IsNullOrEmpty(pokemonId))
            {
                attributes.Add("PokemonId", pokemonId);
            }
            else
            {
            }
            
            // Criar uma pokeball filled (ID 2390) para substituir a orphaned used pokeball
            var filledPokeball = ItemFactory.Instance.Create(2390, orphanedPokeball.Location, null, null, null, attributes);
            
            if (filledPokeball == null)
            {
                return false;
            }
            
            
            // Substituir no container
            container.RemoveItem(orphanedPokeball, 1);
            container.AddItem(filledPokeball);
            
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
    
    /// <summary>
    /// Cleans the creature name to extract only the base name for comparisons
    /// </summary>
    private static string CleanCreatureName(string name)
    {
        if (string.IsNullOrEmpty(name))
            return name;
            
        // Remove "fainted" do nome para obter o nome da criatura
        name = name.Replace("fainted ", "", StringComparison.OrdinalIgnoreCase);
        name = name.Replace("dead ", "", StringComparison.OrdinalIgnoreCase);
        name = name.Replace(" corpse", "", StringComparison.OrdinalIgnoreCase);
        
        // Remove informações de nível do formato [Lv.XX], [lv.XX] ou [XX]
        name = System.Text.RegularExpressions.Regex.Replace(name, @"\s*\[(Lv?\.?)?\d+\]", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        
        // Remove boost info like +1, +2, etc
        name = System.Text.RegularExpressions.Regex.Replace(name, @"\s*\+\d+", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        
        // Remove aspas e outros caracteres de quotação
        name = name.Replace("\"", "");
        name = name.Replace("'", "");
        name = name.Replace("`", "");
        
        name = name.Trim();
        
        // Capitalizar a primeira letra para corresponder ao nome do monstro
        if (!string.IsNullOrEmpty(name))
        {
            name = char.ToUpper(name[0]) + name.Substring(1).ToLower();
        }
        
        return name;
    }
}