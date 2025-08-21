using System.Text;
using System.Text.Json;
using Domain.Common.Contracts.Services;
using Domain.Common.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Domain.Services;

/// <summary>
/// Service for sending Discord notifications via webhooks
/// </summary>
public class DiscordService : IDiscordService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DiscordService> _logger;
    private readonly DiscordConfiguration _discordConfig;

    public DiscordService(HttpClient httpClient, ILogger<DiscordService> logger, IOptions<DiscordConfiguration> discordConfig)
    {
        _httpClient = httpClient;
        _logger = logger;
        _discordConfig = discordConfig.Value;
    }

    /// <summary>
    /// Sends a Pokemon capture notification to Discord
    /// </summary>
    public async Task SendPokemonCaptureNotificationAsync(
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
        DateTime? captureTime = null)
    {
        try
        {
            // Check if Discord integration is enabled
            if (!_discordConfig.Enabled)
            {
                _logger.LogDebug("Discord integration is disabled, skipping notification");
                return;
            }

            // Check if webhook URL is configured
            if (string.IsNullOrEmpty(_discordConfig.Webhooks.PokemonCapture))
            {
                _logger.LogWarning("Discord Pokemon capture webhook URL is not configured");
                return;
            }

            var embed = CreateCaptureEmbed(playerName, pokemonName, pokemonLevel, pokemonNature, pokemonAbility, 
                pokeballType, ivHp, ivAttack, ivDefense, ivSpecialAttack, ivSpecialDefense, ivSpeed, captureTime);
            
            var payload = new
            {
                embeds = new[] { embed }
            };

            var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_discordConfig.Webhooks.PokemonCapture, content);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to send Discord notification. Status: {StatusCode}, Response: {Response}",
                    response.StatusCode, await response.Content.ReadAsStringAsync());
            }
            else
            {
                _logger.LogInformation("Successfully sent Pokemon capture notification for {PlayerName} catching {PokemonName}",
                    playerName, pokemonName);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending Discord notification for Pokemon capture by {PlayerName}", playerName);
        }
    }

    /// <summary>
    /// Creates a Discord embed for Pokemon capture notification
    /// </summary>
    private static object CreateCaptureEmbed(
        string playerName,
        string pokemonName,
        int pokemonLevel,
        string? pokemonNature,
        string? pokemonAbility,
        string? pokeballType,
        int? ivHp,
        int? ivAttack,
        int? ivDefense,
        int? ivSpecialAttack,
        int? ivSpecialDefense,
        int? ivSpeed,
        DateTime? captureTime)
    {
        // Calculate IV total and perfection
        var totalIVs = (ivHp ?? 0) + (ivAttack ?? 0) + (ivDefense ?? 0) + 
                       (ivSpecialAttack ?? 0) + (ivSpecialDefense ?? 0) + (ivSpeed ?? 0);
        var maxIVs = 186; // 31 * 6
        var perfection = Math.Round((double)totalIVs / maxIVs * 100, 1);

        var fields = new List<object>
        {
            new
            {
                name = "Trainer",
                value = $"**{playerName}**",
                inline = true
            },
            new
            {
                name = "Pokemon",
                value = $"**{pokemonName}**",
                inline = true
            },
            new
            {
                name = "Level",
                value = $"**{pokemonLevel}**",
                inline = true
            }
        };

        // Add nature if provided
        if (!string.IsNullOrEmpty(pokemonNature))
        {
            fields.Add(new
            {
                name = "Nature",
                value = $"**{pokemonNature}**",
                inline = true
            });
        }

        // Add ability if provided
        if (!string.IsNullOrEmpty(pokemonAbility))
        {
            fields.Add(new
            {
                name = "Ability",
                value = $"**{pokemonAbility}**",
                inline = true
            });
        }

        // Add pokeball type if provided
        if (!string.IsNullOrEmpty(pokeballType))
        {
            fields.Add(new
            {
                name = "Captured With",
                value = $"**{pokeballType}**",
                inline = true
            });
        }

        // Add IV information if all values are provided
        if (ivHp.HasValue && ivAttack.HasValue && ivDefense.HasValue && 
            ivSpecialAttack.HasValue && ivSpecialDefense.HasValue && ivSpeed.HasValue)
        {
            fields.Add(new
            {
                name = "🧬 Individual Values (IVs)",
                value = $"**HP:** {ivHp}   **ATK:** {ivAttack}   **DEF:** {ivDefense}\n" +
                       $"**SP.ATK:** {ivSpecialAttack}   **SP.DEF:** {ivSpecialDefense}   **SPD:** {ivSpeed}\n" +
                       $"**Total:** {totalIVs}/{maxIVs} ({perfection}% perfection)",
                inline = false
            });
        }

        return new
        {
            title = "🎯 Pokemon Successfully Captured",
            description = $"Trainer **{playerName}** has successfully captured a **{pokemonName}**!",
            color = 0x00FF00, // Green color for success
            fields = fields,
            footer = new
            {
                text = "POrigins Pokemon Server",
                icon_url = "https://cdn.discordapp.com/attachments/your-server-icon.png" // Replace with your server icon
            },
            timestamp = (captureTime ?? DateTime.UtcNow).ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
        };
    }
}
