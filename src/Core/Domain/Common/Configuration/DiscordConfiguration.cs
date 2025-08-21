namespace Domain.Common.Configuration;

/// <summary>
/// Configuration settings for Discord integration
/// </summary>
public class DiscordConfiguration
{
    public const string SectionName = "Discord";
    
    /// <summary>
    /// Whether Discord integration is enabled
    /// </summary>
    public bool Enabled { get; set; } = true;
    
    /// <summary>
    /// Bot name for Discord messages
    /// </summary>
    public string BotName { get; set; } = "Pokemon Capture System";
    
    /// <summary>
    /// Discord webhook URLs configuration
    /// </summary>
    public DiscordWebhooks Webhooks { get; set; } = new();
}

/// <summary>
/// Discord webhook URLs configuration
/// </summary>
public class DiscordWebhooks
{
    /// <summary>
    /// Webhook URL for Pokemon capture notifications
    /// </summary>
    public string PokemonCapture { get; set; } = string.Empty;
}
