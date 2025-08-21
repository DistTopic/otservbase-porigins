using Domain.Items.Items.UsableItems;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Domain.Events
{
    /// <summary>
    /// Event listener that processes Pokemon capture messages from Lua scripts
    /// </summary>
    public class PokemonCaptureEventListener
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<PokemonCaptureEventListener> _logger;
        private readonly Regex _captureMessageRegex;

        public PokemonCaptureEventListener(IServiceProvider serviceProvider, ILogger<PokemonCaptureEventListener> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            
            // Regex to parse capture messages from Lua: [POKEMON_CAPTURE]PlayerName:PokemonGUID
            _captureMessageRegex = new Regex(@"\[POKEMON_CAPTURE\]([^:]+):(.+)", RegexOptions.Compiled);
        }

        /// <summary>
        /// Processes broadcast messages from Lua scripts looking for Pokemon captures
        /// </summary>
        public async Task OnBroadcastMessage(string message)
        {
            try
            {
                var match = _captureMessageRegex.Match(message);
                if (!match.Success)
                    return;

                var playerName = match.Groups[1].Value;
                var pokemonGUID = match.Groups[2].Value;

                _logger.LogDebug("Detected Pokemon capture event: Player={PlayerName}, PokemonGUID={PokemonGUID}", 
                    playerName, pokemonGUID);

                // Get capture handler from DI container
                using var scope = _serviceProvider.CreateScope();
                var captureHandler = scope.ServiceProvider.GetRequiredService<PokemonCaptureHandler>();

                // Process the capture (this would normally retrieve full data from database/cache)
                // For now, we'll construct basic data - in a full implementation,
                // you'd query the database for the Pokemon details by GUID
                await ProcessPokemonCaptureEvent(captureHandler, playerName, pokemonGUID);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing Pokemon capture event from message: {Message}", message);
            }
        }

        private async Task ProcessPokemonCaptureEvent(PokemonCaptureHandler handler, string playerName, string pokemonGUID)
        {
            try
            {
                // In a real implementation, you would:
                // 1. Query the database for the Pokemon details by GUID
                // 2. Construct the full PokemonCaptureData object
                // 3. Pass it to the handler
                
                // For now, we'll create a placeholder that triggers the Discord notification
                var captureData = new PokemonCaptureData
                {
                    GUID = pokemonGUID,
                    Name = "Unknown", // Would be retrieved from DB
                    Level = 1,        // Would be retrieved from DB
                    Nature = "Hardy", // Would be retrieved from DB
                    Ability = "Unknown", // Would be retrieved from DB
                    Shiny = false,    // Would be retrieved from DB
                    IVs = new PokemonIVs(), // Would be retrieved from DB
                    Perfection = 0.0, // Would be calculated from IVs
                    BallType = "Poke Ball", // Would be retrieved from DB
                    CapturedAt = DateTime.Now.ToBinary(),
                    Health = 100
                };

                await handler.ProcessPokemonCapture(playerName, System.Text.Json.JsonSerializer.Serialize(captureData));

                _logger.LogInformation("Successfully processed Pokemon capture event for {PlayerName} with GUID {PokemonGUID}", 
                    playerName, pokemonGUID);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process Pokemon capture event for {PlayerName} with GUID {PokemonGUID}", 
                    playerName, pokemonGUID);
            }
        }
    }
}
