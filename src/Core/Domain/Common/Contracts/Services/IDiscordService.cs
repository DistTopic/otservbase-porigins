using Domain.Entities.Pokemon;

namespace Domain.Common.Contracts.Services;

/// <summary>
/// Service for sending Discord notifications via webhooks
/// </summary>
public interface IDiscordService
{
    /// <summary>
    /// Sends a Pokemon capture notification to Discord
    /// </summary>
    /// <param name="playerName">Name of the player who captured the Pokemon</param>
    /// <param name="pokemonName">Name of the captured Pokemon</param>
    /// <param name="pokemonLevel">Level of the captured Pokemon</param>
    /// <param name="pokemonNature">Nature of the captured Pokemon</param>
    /// <param name="pokemonAbility">Ability of the captured Pokemon</param>
    /// <param name="pokeballType">Type of pokeball used for capture</param>
    /// <param name="ivHp">HP IV of the captured Pokemon</param>
    /// <param name="ivAttack">Attack IV of the captured Pokemon</param>
    /// <param name="ivDefense">Defense IV of the captured Pokemon</param>
    /// <param name="ivSpecialAttack">Special Attack IV of the captured Pokemon</param>
    /// <param name="ivSpecialDefense">Special Defense IV of the captured Pokemon</param>
    /// <param name="ivSpeed">Speed IV of the captured Pokemon</param>
    /// <param name="captureTime">Time when the Pokemon was captured</param>
    /// <returns>Task representing the async operation</returns>
    Task SendPokemonCaptureNotificationAsync(
        string playerName,
        string pokemonName,
        int pokemonLevel,
        string? pokemonNature = null,
        string? pokemonAbility = null,
        string? pokeballType = null,
        int? ivHp = null,
        int? ivAttack = null,
        int? ivDefense = null,
        int? ivSpecialAttack = null,
        int? ivSpecialDefense = null,
        int? ivSpeed = null,
        DateTime? captureTime = null);
}
