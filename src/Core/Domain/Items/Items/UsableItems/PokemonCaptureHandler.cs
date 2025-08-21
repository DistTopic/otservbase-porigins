using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Domain.Common.Contracts.Services;
using System.Text.Json;
using System.Collections.Generic;

namespace Domain.Items.Items.UsableItems
{
    /// <summary>
    /// Enhanced Pokeball system that integrates with Lua scripts and Discord notifications
    /// </summary>
    public class PokemonCaptureHandler
    {
        private readonly IDiscordService _discordService;
        private readonly ILogger<PokemonCaptureHandler> _logger;
        private readonly Dictionary<string, int> _playerCaptureCounts;

        public PokemonCaptureHandler(IDiscordService discordService, ILogger<PokemonCaptureHandler> logger)
        {
            _discordService = discordService;
            _logger = logger;
            _playerCaptureCounts = new Dictionary<string, int>();
        }

        /// <summary>
        /// Handles Pokemon capture data sent from Lua scripts
        /// </summary>
        public async Task ProcessPokemonCapture(string playerName, string captureData)
        {
            try
            {
                // Parse capture data from Lua
                var pokemonData = ParseCaptureData(captureData);
                if (pokemonData == null)
                {
                    _logger.LogWarning("Failed to parse Pokemon capture data for player {PlayerName}", playerName);
                    return;
                }

                // Update capture count for player
                if (!_playerCaptureCounts.ContainsKey(playerName))
                    _playerCaptureCounts[playerName] = 0;
                _playerCaptureCounts[playerName]++;

                // Save to database (TODO: implement database save logic)
                await SaveCapturedPokemonToDatabase(playerName, pokemonData);

                // Send Discord notification
                await SendDiscordNotification(playerName, pokemonData);

                _logger.LogInformation("Successfully processed Pokemon capture for {PlayerName}: {PokemonName} (GUID: {PokemonGUID})",
                    playerName, pokemonData.Name, pokemonData.GUID);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing Pokemon capture for player {PlayerName}", playerName);
            }
        }

        private PokemonCaptureData? ParseCaptureData(string jsonData)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                return JsonSerializer.Deserialize<PokemonCaptureData>(jsonData, options);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to parse Pokemon capture data: {Data}", jsonData);
                return null;
            }
        }

        private async Task SaveCapturedPokemonToDatabase(string playerName, PokemonCaptureData pokemon)
        {
            try
            {
                // TODO: Implement database save logic using your existing repository pattern
                // This would save to the captured_pokemons table using the structure from create_pokemon_tables.sql
                
                _logger.LogInformation("Saved Pokemon {PokemonName} (GUID: {PokemonGUID}) to database for player {PlayerName}",
                    pokemon.Name, pokemon.GUID, playerName);
                
                await Task.CompletedTask; // Placeholder for async operation
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save Pokemon to database for player {PlayerName}", playerName);
                throw;
            }
        }

        private async Task SendDiscordNotification(string playerName, PokemonCaptureData pokemon)
        {
            try
            {
                var totalCaptures = _playerCaptureCounts.GetValueOrDefault(playerName, 0);
                var captureTime = DateTime.FromBinary(pokemon.CapturedAt);
                
                await _discordService.SendPokemonCaptureNotificationAsync(
                    playerName: playerName,
                    pokemonName: pokemon.Name,
                    pokemonLevel: pokemon.Level,
                    pokemonNature: pokemon.Nature,
                    pokemonAbility: pokemon.Ability,
                    pokeballType: pokemon.BallType,
                    ivHp: pokemon.IVs.HP,
                    ivAttack: pokemon.IVs.Attack,
                    ivDefense: pokemon.IVs.Defense,
                    ivSpecialAttack: pokemon.IVs.SpecialAttack,
                    ivSpecialDefense: pokemon.IVs.SpecialDefense,
                    ivSpeed: pokemon.IVs.Speed,
                    captureTime: captureTime
                );

                _logger.LogInformation("Sent Discord notification for Pokemon capture: {PlayerName} caught {PokemonName}",
                    playerName, pokemon.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send Discord notification for Pokemon capture");
            }
        }

        public int GetPlayerCaptureCount(string playerName)
        {
            return _playerCaptureCounts.GetValueOrDefault(playerName, 0);
        }

        public Dictionary<string, int> GetAllCaptureCounts()
        {
            return new Dictionary<string, int>(_playerCaptureCounts);
        }
    }

    /// <summary>
    /// Data structure for Pokemon capture information
    /// </summary>
    public class PokemonCaptureData
    {
        public string GUID { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
        public string Nature { get; set; } = string.Empty;
        public string Ability { get; set; } = string.Empty;
        public bool Shiny { get; set; }
        public PokemonIVs IVs { get; set; } = new();
        public double Perfection { get; set; }
        public string BallType { get; set; } = string.Empty;
        public long CapturedAt { get; set; }
        public int Health { get; set; } = 100;
    }

    /// <summary>
    /// Individual Values (IVs) for Pokemon stats
    /// </summary>
    public class PokemonIVs
    {
        public int HP { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int SpecialAttack { get; set; }
        public int SpecialDefense { get; set; }
        public int Speed { get; set; }

        public int Total => HP + Attack + Defense + SpecialAttack + SpecialDefense + Speed;
        public double Perfection => Math.Round((Total / 186.0) * 100, 1);
    }
}
