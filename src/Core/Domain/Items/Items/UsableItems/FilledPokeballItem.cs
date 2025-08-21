using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types.Usable;
using Domain.Common.Contracts.Items.Types;
using Domain.Common.Contracts.Services;
using Domain.Common.Contracts.World;
using Domain.Common.Contracts.World.Tiles;
using Domain.Common.Contracts.Infrastructure;
using Domain.Common.Location;
using Domain.Common.Location.Structs;
using Domain.Items.Bases;
using Domain.Items.Factories;
using Domain.Creatures.Factories;
using Domain.World.Map;
using Domain.Chat;
using Domain.Entities.Pokemon;
using Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Text;

namespace Domain.Items.Items.UsableItems;

public class FilledPokeballItem : BaseItem
{
    private IPokemonService _pokemonService => ServiceLocator.GetPokemonService();
    
    // Cooldown para prevenir spam de uso (3 segundos)
    private static readonly ConcurrentDictionary<uint, DateTime> _playerCooldowns = new();
    private static readonly TimeSpan CooldownDuration = TimeSpan.FromSeconds(3);
    
    public FilledPokeballItem(IItemType type, Location location) : base(type, location)
    {
        // Log Pokemon ID if exists
        if (Attributes?.HasCustomAttribute("CapturedCreature") == true)
        {
            var capturedCreature = Attributes.GetCustomAttribute("CapturedCreature");
        }
        else
        {
        }
    }

    /// <summary>
    /// Override GetLookText to show Pokemon information when examining the pokeball
    /// </summary>
    public override string GetLookText(bool isClose = false, bool showInternalDetails = false)
    {
        var baseText = base.GetLookText(isClose, showInternalDetails);
        
        var creatureName = Attributes?.GetCustomAttribute("CapturedCreature")?.ToString();
        var creatureInfo = Attributes?.GetCustomAttribute("CreatureInfo")?.ToString();
        
        if (!string.IsNullOrEmpty(creatureName))
        {
            try
            {
                // Try to get detailed Pokemon data from database
                var displayText = new StringBuilder(baseText);
                displayText.AppendLine();
                
                // Get Pokemon data from stored ID
                var pokemonIdStr = Attributes?.GetCustomAttribute("PokemonId")?.ToString();
                if (!string.IsNullOrEmpty(pokemonIdStr))
                {
                    var pokemonService = ServiceLocator.GetPokemonService();
                    var pokemonTask = pokemonService.GetCapturedPokemon(pokemonIdStr);
                    var pokemonData = pokemonTask.GetAwaiter().GetResult();
                    
                    if (pokemonData != null)
                    {
                        // Generate detailed description with all Pokemon info using markdown tables
                        var genderText = GetGenderText(pokemonData.Gender);
                        var natureText = pokemonData.Nature.ToString();
                        var abilityText = !string.IsNullOrEmpty(pokemonData.Ability) ? pokemonData.Ability : "Unknown";
                        var shinyText = pokemonData.IsShiny ? " ✨" : "";
                        
                        displayText.AppendLine($"**Contains: {pokemonData.PokemonName}{shinyText} [Lv.{pokemonData.Level}] {genderText}**");
                        displayText.AppendLine();
                        
                        // Basic information table
                        displayText.AppendLine("| Attribute | Value |");
                        displayText.AppendLine("|-----------|-------|");
                        displayText.AppendLine($"| Ability | {abilityText} |");
                        displayText.AppendLine($"| Nature | {natureText} |");
                        displayText.AppendLine($"| HP | {pokemonData.CurrentHealth}/{pokemonData.MaxHealth} |");
                        displayText.AppendLine();
                        
                        // Stats table with color coding for boosts
                        displayText.AppendLine("**Base Stats:**");
                        displayText.AppendLine("| Stat | Base | Current | IV |");
                        displayText.AppendLine("|------|------|---------|-------|");
                        displayText.AppendLine($"| HP | {pokemonData.BaseHp} | <span style=\"color: {GetStatColor(pokemonData.HpStat, pokemonData.BaseHp)}\">{pokemonData.HpStat}</span> | {pokemonData.IVHp} |");
                        displayText.AppendLine($"| Attack | {pokemonData.BaseAttack} | <span style=\"color: {GetStatColor(pokemonData.Attack, pokemonData.BaseAttack)}\">{pokemonData.Attack}</span> | {pokemonData.IVAttack} |");
                        displayText.AppendLine($"| Defense | {pokemonData.BaseDefense} | <span style=\"color: {GetStatColor(pokemonData.Defense, pokemonData.BaseDefense)}\">{pokemonData.Defense}</span> | {pokemonData.IVDefense} |");
                        displayText.AppendLine($"| Sp. Attack | {pokemonData.BaseSpecialAttack} | <span style=\"color: {GetStatColor(pokemonData.SpecialAttack, pokemonData.BaseSpecialAttack)}\">{pokemonData.SpecialAttack}</span> | {pokemonData.IVSpecialAttack} |");
                        displayText.AppendLine($"| Sp. Defense | {pokemonData.BaseSpecialDefense} | <span style=\"color: {GetStatColor(pokemonData.SpecialDefense, pokemonData.BaseSpecialDefense)}\">{pokemonData.SpecialDefense}</span> | {pokemonData.IVSpecialDefense} |");
                        displayText.AppendLine($"| Speed | {pokemonData.BaseSpeed} | <span style=\"color: {GetStatColor(pokemonData.Speed, pokemonData.BaseSpeed)}\">{pokemonData.Speed}</span> | {pokemonData.IVSpeed} |");
                        
                        // Add EV information if any
                        var totalEVs = pokemonData.EVHp + pokemonData.EVAttack + pokemonData.EVDefense + 
                                      pokemonData.EVSpecialAttack + pokemonData.EVSpecialDefense + pokemonData.EVSpeed;
                        
                        if (totalEVs > 0)
                        {
                            displayText.AppendLine();
                            displayText.AppendLine("**Effort Values (EVs):**");
                            displayText.AppendLine("| Stat | EV Value |");
                            displayText.AppendLine("|------|----------|");
                            displayText.AppendLine($"| HP | {pokemonData.EVHp} |");
                            displayText.AppendLine($"| Attack | {pokemonData.EVAttack} |");
                            displayText.AppendLine($"| Defense | {pokemonData.EVDefense} |");
                            displayText.AppendLine($"| Sp. Attack | {pokemonData.EVSpecialAttack} |");
                            displayText.AppendLine($"| Sp. Defense | {pokemonData.EVSpecialDefense} |");
                            displayText.AppendLine($"| Speed | {pokemonData.EVSpeed} |");
                            displayText.AppendLine($"| **Total** | **{totalEVs}**/510 |");
                        }
                        
                        // Add happiness if relevant
                        if (pokemonData.Happiness != 50) // 50 is default
                        {
                            displayText.AppendLine();
                            displayText.Append($"Happiness: {pokemonData.Happiness}/255");
                        }
                        
                        // Add held items if any
                        if (!string.IsNullOrEmpty(pokemonData.HeldItem1) || !string.IsNullOrEmpty(pokemonData.HeldItem2))
                        {
                            displayText.AppendLine();
                            var heldItems = new List<string>();
                            if (!string.IsNullOrEmpty(pokemonData.HeldItem1)) heldItems.Add(pokemonData.HeldItem1);
                            if (!string.IsNullOrEmpty(pokemonData.HeldItem2)) heldItems.Add(pokemonData.HeldItem2);
                            displayText.Append($"Held Items: {string.Join(", ", heldItems)}");
                        }
                        
                        return displayText.ToString();
                    }
                }
                
                // Fallback to simple description if no detailed data
                displayText.Append($"Contains: {creatureName}");
                
                return displayText.ToString();
            }
            catch (Exception ex)
            {
                // Fallback to simple description
                var fallbackText = new StringBuilder(baseText);
                fallbackText.AppendLine();
                fallbackText.Append($"Contains: {creatureName}");
                return fallbackText.ToString();
            }
        }
        
        return baseText;
    }
    
    /// <summary>
    /// Converts gender enum to readable text
    /// </summary>
    private string GetGenderText(PokemonGender gender)
    {
        return gender switch
        {
            PokemonGender.Male => "♂", 
            PokemonGender.Female => "♀", 
            _ => ""   // Genderless
        };
    }

    public override async void Use(IPlayer usedBy)
    {
        
        try
        {
            // Verificar cooldown para prevenir spam
            var now = DateTime.UtcNow;
            if (_playerCooldowns.TryGetValue(usedBy.CreatureId, out var lastUse) && 
                now - lastUse < CooldownDuration)
            {
                var remainingTime = CooldownDuration - (now - lastUse);
                usedBy.Say($"You must wait {remainingTime.TotalSeconds:F1} seconds before using another pokeball.", SpeechType.MonsterSay);
                return;
            }
            
            // Atualizar cooldown
            _playerCooldowns[usedBy.CreatureId] = now;
            
            // Recuperar o nome da criatura capturada dos atributos do item
            var creatureName = Attributes.GetCustomAttribute("CapturedCreature")?.ToString();
            
            if (string.IsNullOrEmpty(creatureName))
            {
                usedBy.Say("This pokeball is empty!", SpeechType.MonsterSay);
                return;
            }

            
            // Limpar pokebolas órfãs antes de sumonar
            await CleanupOrphanedUsedPokeballs();
            
            // Sumonar a criatura capturada diretamente
            if (await SummonCreature(usedBy, creatureName))
            {
                usedBy.Say($"Go, {creatureName}!", SpeechType.MonsterSay);
                
                // Transformar o item atual diretamente em vez de criar um novo
                TransformToUsedPokeball(usedBy, creatureName);
            }
            else
            {
                usedBy.Say($"Failed to summon {creatureName}!", SpeechType.MonsterSay);
                
                // Remover cooldown se falhou
                _playerCooldowns.TryRemove(usedBy.CreatureId, out _);
            }
        }
        catch (Exception ex)
        {
            usedBy.Say("An error occurred while using the pokeball.", SpeechType.MonsterSay);
            
            // Remover cooldown se houve erro
            _playerCooldowns.TryRemove(usedBy.CreatureId, out _);
        }
    }

    private async Task CleanupOrphanedUsedPokeballs()
    {
        try
        {
            // Placeholder para limpeza futura - por enquanto não faz nada
            // Para evitar interferência com o funcionamento normal das pokeballs
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
        }
    }

    private async Task<bool> SummonCreature(IPlayer player, string creatureName)
    {
        
        try
        {
            // Clean the creature name to ensure it's just the base name for monster creation
            string cleanCreatureName = CleanCreatureName(creatureName);
            
            // Get stored Pokemon ID from the pokeball
            var pokemonIdStr = Attributes?.GetCustomAttribute("PokemonId")?.ToString();
            string displayName = cleanCreatureName;
            int pokemonLevel = 1;
            
            if (!string.IsNullOrEmpty(pokemonIdStr))
            {
                var pokemonService = ServiceLocator.GetPokemonService();
                var pokemonData = await pokemonService.GetCapturedPokemon(pokemonIdStr);
                if (pokemonData != null)
                {
                    displayName = pokemonData.PokemonName;
                    pokemonLevel = pokemonData.Level;
                }
            }
            
            
            // Store the formatted display name for later use
            string pokemonDisplayName = displayName;
            if (!string.IsNullOrEmpty(pokemonIdStr))
            {
                var pokemonService = ServiceLocator.GetPokemonService();
                var pokemonData = await pokemonService.GetCapturedPokemon(pokemonIdStr);
                if (pokemonData != null)
                {
                    // Use the CapturedPokemon.DisplayName which includes level formatting
                    pokemonDisplayName = pokemonData.DisplayName;
                }
            }
            
            // Verificar se o player já tem summons ativos
            
            // Primeiro, remover qualquer summon existente do mesmo tipo (cleanup de duplicatas)
            var existingSameName = player.Summons
                .Where(s => CleanCreatureName(s.Name).Equals(cleanCreatureName, StringComparison.OrdinalIgnoreCase))
                .ToList();
                
            if (existingSameName.Any())
            {
                foreach (var duplicate in existingSameName)
                {
                    try
                    {
                        // Primeiro fazer dismiss
                        duplicate.Dismiss();
                        
                        // Fallback to direct map removal since we can't reference Server layer from Domain
                        // The main GameCreatureManager fixes are already in place for the server layer
                        if (Map.Instance != null)
                        {
                            var tileAtLocation = Map.Instance[duplicate.Location];
                            if (tileAtLocation?.TopCreatureOnStack == duplicate)
                            {
                                Map.Instance.RemoveCreature(duplicate);
                            }
                            else
                            {
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
                
                // Verificar novamente após cleanup
            }
            
            // Agora verificar limite de summons (máximo 1 por player)
            var remainingSummons = player.Summons.ToList();
            if (remainingSummons.Count > 0)
            {
                foreach (var existingSummon in remainingSummons)
                {
                }
                player.Say("You already have a creature summoned! Dismiss it first before summoning another.", SpeechType.MonsterSay);
                return false;
            }

            // Usar o CreatureFactory diretamente
            var creatureFactory = CreatureFactory.Instance;
            if (creatureFactory == null)
            {
                return false;
            }
            
            
            // Criar o summon da criatura para o player com level e boost
            IMonster summon;
            if (pokemonLevel > 1)
            {
                // Usar level do Pokemon capturado
                ushort level = (ushort)Math.Max(1, pokemonLevel);
                ushort boost = 0; // Por enquanto sem boost, pode ser adicionado depois
                
                summon = creatureFactory.CreateSummon(cleanCreatureName, player, level, boost);
            }
            else
            {
                // Fallback para level padrão se não tiver dados do Pokemon
                summon = creatureFactory.CreateSummon(cleanCreatureName, player);
            }
            
            if (summon == null)
            {
                return false;
            }
            
            
            // Apply the Pokemon display name with level information if available
            if (!string.IsNullOrEmpty(pokemonDisplayName) && pokemonDisplayName != cleanCreatureName)
            {
                try
                {
                    // Try to set the custom name using reflection or available methods
                    var summonType = summon.GetType();
                    var nameProperty = summonType.GetProperty("Name", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                    if (nameProperty != null && nameProperty.CanWrite)
                    {
                        nameProperty.SetValue(summon, pokemonDisplayName);
                    }
                    else
                    {
                    }
                }
                catch (Exception ex)
                {
                }
            }
            
            // Tentar spawnar nas posições vizinhas do player
            foreach (var neighbourPosition in player.Location.Neighbours)
            {
                // Obter o tile através do Map estático
                var neighbourTile = Map.Instance?[neighbourPosition];
                if (neighbourTile is IDynamicTile dynamicTile && 
                    !dynamicTile.HasCreature && 
                    !dynamicTile.HasFlag(TileFlags.Unpassable) && 
                    !dynamicTile.HasTeleport(out _))
                {
                    summon.Born(neighbourPosition);
                    
                    return true;
                }
            }
            
            return false;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
    
    /// <summary>
    /// Cleans the creature name to extract only the base name for monster creation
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
    
    private void TransformToUsedPokeball(IPlayer player, string creatureName)
    {
        
        try
        {
            // Criar descrição personalizada para o item
            var description = $"Contains: {creatureName}";
            
            
            // Get existing PokemonId if it exists
            var pokemonId = Attributes?.GetCustomAttribute("PokemonId")?.ToString();
            
            // Criar o novo item 2391 (used pokeball) na mesma posição
            var customAttributes = new Dictionary<string, IConvertible> 
            { 
                { "CapturedCreature", creatureName },
                { "CreatureInfo", description }
            };
            
            // Preserve PokemonId if it exists
            if (!string.IsNullOrEmpty(pokemonId))
            {
                customAttributes.Add("PokemonId", pokemonId);
            }
            else
            {
            }
            
            var usedPokeball = ItemFactory.Instance.Create(2391, Location, null, null, null, customAttributes);
            
            if (usedPokeball == null)
            {
                return;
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
                    container.AddItem(usedPokeball);
                }
            }
            else if (Location.Type == LocationType.Ground)
            {
                // Item está no chão
                if (Map.Instance?[Location] is IDynamicTile tile)
                {
                    tile.ReplaceItem(this, usedPokeball);
                }
            }
        }
        catch (Exception ex)
        {
        }
    }

    /// <summary>
    /// Gets the color for displaying stat values based on whether they are boosted or reduced
    /// </summary>
    /// <param name="currentStat">Current stat value</param>
    /// <param name="baseStat">Base stat value</param>
    /// <returns>Color string for HTML/markdown formatting</returns>
    private string GetStatColor(int currentStat, int baseStat)
    {
        if (currentStat > baseStat)
        {
            return "green"; // Positive boost
        }
        else if (currentStat < baseStat)
        {
            return "red"; // Negative boost/reduction
        }
        else
        {
            return "black"; // No change
        }
    }

    public static bool IsApplicable(IItemType type)
    {
        bool result = type.ServerId == 2390;
        return result;
    }
}