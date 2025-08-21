using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Services;
using Domain.Common.Contracts.Infrastructure;
using Domain.Chat;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PoriginsServer.Server.Events.Creature;

/// <summary>
/// Handles experience sharing between players and their active Pokemon
/// </summary>
public class PokemonExperienceEventHandler
{
    /// <summary>
    /// Shares experience with active Pokemon when player gains experience
    /// </summary>
    public static async Task HandlePlayerExperienceGain(IPlayer player, long experienceGained)
    {
        try
        {
            // Get active Pokemon summons
            var activePokemon = player.Summons.ToList();
            
            if (!activePokemon.Any())
                return;

            // Get Pokemon service through ServiceLocator
            var pokemonService = ServiceLocator.GetPokemonService();
            
            foreach (var pokemon in activePokemon)
            {
                try
                {
                    // Get Pokemon data from attributes or database
                    var pokemonData = await GetPokemonDataFromSummon(pokemon, pokemonService);
                    if (pokemonData == null)
                        continue;
                    
                    // Apply experience to Pokemon
                    bool leveledUp = pokemonData.AddExperience(experienceGained);
                    
                    // Save Pokemon data
                    await pokemonService.UpdatePokemon(pokemonData);
                    
                    if (leveledUp)
                    {
                        player.Say($"Your {pokemonData.DisplayName} leveled up!", SpeechType.MonsterSay);
                        player.Say($"It gained 5 EV points to distribute!", SpeechType.MonsterSay);

                        // Update summon name to reflect new level
                        await UpdateSummonDisplayName(pokemon, pokemonData.DisplayName);
                    }
                }
                catch (Exception ex)
                {
                }
            }
        }
        catch (Exception ex)
        {
        }
    }
    
    /// <summary>
    /// Gets Pokemon data from a summon creature
    /// </summary>
    private static async Task<Domain.Entities.Pokemon.CapturedPokemon?> GetPokemonDataFromSummon(
        ICreature summon, 
        IPokemonService pokemonService)
    {
        try
        {
            // Try to get Pokemon ID from summon metadata/attributes
            // For now, we'll search by player ID and Pokemon name
            if (!(summon is ISummon pokemonSummon)) return null;
            
            var player = pokemonSummon.Master as IPlayer;
            if (player == null) return null;
            
            var pokemonList = await pokemonService.GetPlayerPokemon((int)player.CreatureId);
            return pokemonList.FirstOrDefault(p => p.PokemonName.Equals(summon.Name, StringComparison.OrdinalIgnoreCase));
        }
        catch (Exception ex)
        {
            return null;
        }
    }
    
    /// <summary>
    /// Updates the display name of a summon to reflect level changes
    /// </summary>
    private static async Task UpdateSummonDisplayName(ICreature summon, string newDisplayName)
    {
        try
        {
            // This would require access to the creature's name property
            // Implementation depends on the creature system architecture
            
            // TODO: Implement summon name update if possible
            // summon.Name = newDisplayName;
        }
        catch (Exception ex)
        {
        }
    }
}