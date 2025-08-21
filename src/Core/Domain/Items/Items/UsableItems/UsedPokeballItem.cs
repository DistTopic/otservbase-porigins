using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types.Usable;
using Domain.Common.Contracts.Services;
using Domain.Common.Contracts.World;
using Domain.Common.Contracts.World.Tiles;
using Domain.Common.Contracts.Infrastructure;
using Domain.Common.Location;
using Domain.Common.Location.Structs;
using Domain.Items.Bases;
using Domain.Items.Factories;
using Domain.World.Map;
using Domain.Chat;
using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Text;

namespace Domain.Items.Items.UsableItems;

public class UsedPokeballItem : BaseItem
{
    // Cooldown para prevenir spam de recall (2 segundos)
    private static readonly ConcurrentDictionary<uint, DateTime> _playerRecallCooldowns = new();
    private static readonly TimeSpan RecallCooldownDuration = TimeSpan.FromSeconds(2);
    
    public UsedPokeballItem(IItemType type, Location location) : base(type, location)
    {
        
        // Log custom attributes if any exist
        if (Attributes?.HasCustomAttribute("CapturedCreature") == true)
        {
            var capturedCreature = Attributes.GetCustomAttribute("CapturedCreature");
        }
        else
        {
        }
    }

    /// <summary>
    /// Override GetLookText to show Pokemon information when examining the used pokeball
    /// </summary>
    public override string GetLookText(bool isClose = false, bool showInternalDetails = false)
    {
        var baseText = base.GetLookText(isClose, showInternalDetails);
        
        // Get Pokemon information from attributes
        var creatureName = Attributes?.GetCustomAttribute("CapturedCreature")?.ToString();
        var creatureInfo = Attributes?.GetCustomAttribute("CreatureInfo")?.ToString();
        
        if (!string.IsNullOrEmpty(creatureName))
        {
            // Try to get detailed Pokemon data
            var displayText = new StringBuilder(baseText);
            
            if (!string.IsNullOrEmpty(creatureInfo))
            {
                displayText.AppendLine();
                displayText.Append($"It currently holds {creatureName} (summoned).");
            }
            else
            {
                displayText.AppendLine();
                displayText.Append($"Contains: {creatureName} (summoned)");
            }
            
            return displayText.ToString();
        }
        
        return baseText;
    }

    public override void Use(IPlayer usedBy)
    {
        
        try
        {
            // Verificar cooldown para prevenir spam de recall
            var now = DateTime.UtcNow;
            if (_playerRecallCooldowns.TryGetValue(usedBy.CreatureId, out var lastRecall) && 
                now - lastRecall < RecallCooldownDuration)
            {
                var remainingTime = RecallCooldownDuration - (now - lastRecall);
                usedBy.Say($"You must wait {remainingTime.TotalSeconds:F1} seconds before recalling.", SpeechType.MonsterSay);
                return;
            }
            
            // Atualizar cooldown
            _playerRecallCooldowns[usedBy.CreatureId] = now;
            
            // Recuperar o nome da criatura capturada dos atributos do item
            var creatureName = Attributes.GetCustomAttribute("CapturedCreature")?.ToString();
            
            if (string.IsNullOrEmpty(creatureName))
            {
                usedBy.Say("This pokeball doesn't seem to have a Pokemon associated with it.", SpeechType.MonsterSay);
                return;
            }

            if (!DoesPokemonExistInWorld(usedBy, creatureName))
            {;
                usedBy.Say($"{creatureName} has returned to its pokeball automatically.", SpeechType.MonsterSay);

                TransformToFilledPokeball(usedBy);
                return;
            }

            if (RecallPokemon(usedBy, creatureName))
            {
                usedBy.Say($"Return, {creatureName}!", SpeechType.MonsterSay);
                TransformToFilledPokeball(usedBy);
            }
            else
            {
                usedBy.Say($"Could not find {creatureName} to recall!", SpeechType.MonsterSay);
                
                usedBy.Say($"{creatureName} has returned to its pokeball automatically.", SpeechType.MonsterSay);
                TransformToFilledPokeball(usedBy);
                
                // Remover cooldown se falhou
                _playerRecallCooldowns.TryRemove(usedBy.CreatureId, out _);
            }
        }
        catch (Exception ex)
        {
            usedBy.Say("An error occurred while using the pokeball.", SpeechType.MonsterSay);
            
            // Remover cooldown se houve erro
            _playerRecallCooldowns.TryRemove(usedBy.CreatureId, out _);
        }
    }

    private bool DoesPokemonExistInWorld(IPlayer player, string creatureName)
    {
        try
        {
            // Clean the creature name to match against summon names
            string cleanCreatureName = CleanCreatureName(creatureName);
            
            // Verificar se o player tem summons ativos com este nome
            var activeSummons = player.Summons
                .Where(s => CleanCreatureName(s.Name).Equals(cleanCreatureName, StringComparison.OrdinalIgnoreCase))
                .ToList();
            
            bool exists = activeSummons.Any();
            
            return exists;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    private bool RecallPokemon(IPlayer player, string creatureName)
    {
        
        try
        {
            // Clean the creature name to match against summon names
            string cleanCreatureName = CleanCreatureName(creatureName);
            
            // Encontrar TODOS os summons ativos do player com o nome correspondente (para cleanup de duplicatas)
            var summonsToRecall = player.Summons
                .Where(s => CleanCreatureName(s.Name).Equals(cleanCreatureName, StringComparison.OrdinalIgnoreCase))
                .ToList();
            
            if (!summonsToRecall.Any())
            {
                foreach (var summon in player.Summons)
                {
                }
                return false;
            }
            
            
            bool anyRecalled = false;
            
            // Recall todos os summons encontrados (cleanup de duplicatas)
            foreach (var summonToRecall in summonsToRecall)
            {
                try
                {
                    
                    // Fallback to direct map removal since we can't reference Server layer from Domain
                    // The main GameCreatureManager fixes are already in place for the server layer
                    summonToRecall.Dismiss();
                    
                    if (Map.Instance != null)
                    {
                        var tileAtLocation = Map.Instance[summonToRecall.Location];
                        if (tileAtLocation != null && tileAtLocation.TopCreatureOnStack == summonToRecall)
                        {
                            Map.Instance.RemoveCreature(summonToRecall);
                        }
                    }
                    
                    anyRecalled = true;
                }
                catch (Exception ex)
                {
                }
            }
            
            
            return anyRecalled;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    private void TransformToFilledPokeball(IPlayer player)
    {
        
        try
        {
            // Preservar os atributos CapturedCreature e PokemonId
            var capturedCreature = Attributes.GetCustomAttribute("CapturedCreature");
            var pokemonId = Attributes.GetCustomAttribute("PokemonId")?.ToString();
            
            // Create attributes dictionary with both CapturedCreature and PokemonId
            var attributes = new Dictionary<string, IConvertible> { { "CapturedCreature", capturedCreature } };
            if (!string.IsNullOrEmpty(pokemonId))
            {
                attributes.Add("PokemonId", pokemonId);
            }
            else
            {
            }
            
            // Criar o novo item 2390 (filled pokeball) na mesma posição
            var filledPokeball = ItemFactory.Instance.Create(2390, Location, null, null, null, attributes);
            
            if (filledPokeball == null)
            {
                return;
            }
            
            if (!string.IsNullOrEmpty(pokemonId))
            {
            }
            
            // Substituir este item pelo novo item na posição atual
            if (Location.Type == LocationType.Container && player.Inventory != null)
            {
                // Item está no inventário do player
                var container = player.Containers[Location.ContainerId] ?? player.Inventory.BackpackSlot;
                if (container != null)
                {
                    // Remover o item atual e adicionar o novo
                                            container.RemoveItem(this, 1);
                    container.AddItem(filledPokeball);
                }
            }
            else if (Location.Type == LocationType.Ground)
            {
                // Item está no chão
                if (Map.Instance?[Location] is IDynamicTile tile)
                {
                    tile.ReplaceItem(this, filledPokeball);
                }
            }
        }
        catch (Exception ex)
        {
        }
    }

    public static bool IsApplicable(IItemType type)
    {
        bool result = type.ServerId == 2391;
        return result;
    }
    
    /// <summary>
    /// Cleans the creature name to extract only the base name for comparisons
    /// </summary>
    private string CleanCreatureName(string name)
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