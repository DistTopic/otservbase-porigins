namespace PoriginsServer.Game.Core.Domain.Common.Contracts.Services;

public interface IChatChannelService
{
    /// <summary>
    /// Sends a capture attempt message to the default channel
    /// </summary>
    Task SendCaptureAttemptAsync(string playerName, string pokemonName, int ballsUsed);

    /// <summary>
    /// Sends a message to the default channel about pokeball usage
    /// </summary>
    Task SendPokeballUsageMessageAsync(string playerName, string pokemonName, string pokeballType, int ballsUsed);

    /// <summary>
    /// Sends a capture success message to the default channel
    /// </summary>
    Task SendCaptureSuccessMessageAsync(string playerName, string pokemonName, string pokeballType, int totalBallsUsed);

    /// <summary>
    /// Sends a depot notification message
    /// </summary>
    Task SendDepotNotificationAsync(string playerName, string pokemonName);
}
