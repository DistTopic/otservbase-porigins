using Microsoft.Extensions.Logging;
using PoriginsServer.Game.Core.Domain.Common.Contracts.Services;
using Domain.Chat;
using Domain.Common.Contracts.Creatures;

namespace PoriginsServer.Game.Core.Domain.Services;

public class ChatChannelService : IChatChannelService
{
    private readonly ILogger<ChatChannelService> _logger;

    public ChatChannelService(ILogger<ChatChannelService> logger)
    {
        _logger = logger;
    }

    public async Task SendCaptureAttemptAsync(string playerName, string pokemonName, int ballsUsed)
    {
        try
        {
            var message = $"🎯 {playerName} throws a Pokeball at {pokemonName}! (Attempt #{ballsUsed})";
            
            // Send to default channel (ID: 0)
            await SendToDefaultChannelAsync(message);
            
            _logger.LogInformation("Sent capture attempt message for player {PlayerName} (attempt #{Attempt})", playerName, ballsUsed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending capture attempt message for player {PlayerName}", playerName);
        }
    }

    public async Task SendPokeballUsageMessageAsync(string playerName, string pokemonName, string pokeballType, int ballsUsed)
    {
        try
        {
            var message = $"🔴 {playerName} throws a {pokeballType} at {pokemonName}! (Attempt #{ballsUsed})";
            
            // Send to default channel (ID: 0)
            await SendToDefaultChannelAsync(message);
            
            _logger.LogInformation("Sent pokeball usage message for player {PlayerName}", playerName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending pokeball usage message for player {PlayerName}", playerName);
        }
    }

    public async Task SendCaptureSuccessMessageAsync(string playerName, string pokemonName, string pokeballType, int totalBallsUsed)
    {
        try
        {
            var message = $"🎉 Congratulations {playerName}! You captured {pokemonName} with a {pokeballType} after {totalBallsUsed} attempts!";
            
            // Send to default channel (ID: 0)
            await SendToDefaultChannelAsync(message);
            
            _logger.LogInformation("Sent capture success message for player {PlayerName}", playerName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending capture success message for player {PlayerName}", playerName);
        }
    }

    public async Task SendDepotNotificationAsync(string playerName, string pokemonName)
    {
        try
        {
            var message = $"📦 {playerName}'s party is full! {pokemonName} has been sent to the mail box.";
            
            // Send to default channel (ID: 0)
            await SendToDefaultChannelAsync(message);
            
            _logger.LogInformation("Sent depot notification message for player {PlayerName}", playerName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending depot notification message for player {PlayerName}", playerName);
        }
    }

    private async Task SendToDefaultChannelAsync(string message)
    {
        try
        {
            // Note: In a full implementation, this would interface with the actual chat system
            // For now, we'll just log the message that should be sent to the default channel
            _logger.LogInformation("DEFAULT CHANNEL MESSAGE: {Message}", message);
            
            // TODO: Integrate with actual chat channel system
            // This would typically involve:
            // - Getting the default channel from a chat manager
            // - Sending the message to all players in that channel
            // - Using the proper chat message format and color coding
            
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message to default channel: {Message}", message);
        }
    }
}
