using Domain.Common.Contracts.Services;
using PoriginsServer.Game.Core.Domain.Common.Contracts.Services;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Domain.Common.Contracts.Infrastructure;

/// <summary>
/// Service locator para resolver dependências no Domain layer
/// </summary>
public static class ServiceLocator
{
    private static IPokemonService? _pokemonService;
    private static IDiscordService? _discordService;
    private static IChatChannelService? _chatChannelService;
    private static IMailBoxService? _mailBoxService;
    private static IDepotService? _depotService;
    private static IStashService? _stashService;
    private static IServiceProvider? _serviceProvider;
    
    /// <summary>
    /// Define a instância do PokemonService
    /// </summary>
    public static void SetPokemonService(IPokemonService pokemonService)
    {
        _pokemonService = pokemonService;
    }
    
    /// <summary>
    /// Define a instância do DiscordService
    /// </summary>
    public static void SetDiscordService(IDiscordService discordService)
    {
        _discordService = discordService;
    }
    
    /// <summary>
    /// Define a instância do ChatChannelService
    /// </summary>
    public static void SetChatChannelService(IChatChannelService chatChannelService)
    {
        _chatChannelService = chatChannelService;
    }
    
    /// <summary>
    /// Define a instância do MailBoxService
    /// </summary>
    public static void SetMailBoxService(IMailBoxService mailBoxService)
    {
        _mailBoxService = mailBoxService;
    }
    
    /// <summary>
    /// Define a instância do DepotService
    /// </summary>
    public static void SetDepotService(IDepotService depotService)
    {
        _depotService = depotService;
    }
    
    /// <summary>
    /// Define a instância do StashService
    /// </summary>
    public static void SetStashService(IStashService stashService)
    {
        _stashService = stashService;
    }
    
    /// <summary>
    /// Define o ServiceProvider para resolução genérica de serviços
    /// </summary>
    public static void SetServiceProvider(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    
    /// <summary>
    /// Obtém a instância do PokemonService
    /// </summary>
    public static IPokemonService GetPokemonService()
    {
        if (_pokemonService == null)
        {
            throw new InvalidOperationException("PokemonService not initialized. Call ServiceLocator.SetPokemonService() first.");
        }
        
        return _pokemonService;
    }
    
    /// <summary>
    /// Obtém a instância do DiscordService
    /// </summary>
    public static IDiscordService GetDiscordService()
    {
        if (_discordService == null)
        {
            throw new InvalidOperationException("DiscordService not initialized. Call ServiceLocator.SetDiscordService() first.");
        }
        
        return _discordService;
    }
    
    /// <summary>
    /// Obtém a instância do ChatChannelService
    /// </summary>
    public static IChatChannelService GetChatChannelService()
    {
        if (_chatChannelService == null)
        {
            throw new InvalidOperationException("ChatChannelService not initialized. Call ServiceLocator.SetChatChannelService() first.");
        }
        
        return _chatChannelService;
    }
    
    /// <summary>
    /// Obtém a instância do MailBoxService
    /// </summary>
    public static IMailBoxService GetMailBoxService()
    {
        if (_mailBoxService == null)
        {
            throw new InvalidOperationException("MailBoxService not initialized. Call ServiceLocator.SetMailBoxService() first.");
        }
        
        return _mailBoxService;
    }
    
    /// <summary>
    /// Obtém a instância do DepotService
    /// </summary>
    public static IDepotService GetDepotService()
    {
        if (_depotService == null)
        {
            throw new InvalidOperationException("DepotService not initialized. Call ServiceLocator.SetDepotService() first.");
        }
        
        return _depotService;
    }
    
    /// <summary>
    /// Obtém a instância do StashService
    /// </summary>
    public static IStashService GetStashService()
    {
        if (_stashService == null)
        {
            throw new InvalidOperationException("StashService not initialized. Call ServiceLocator.SetStashService() first.");
        }
        
        return _stashService;
    }
    
    /// <summary>
    /// Obtém um serviço através do ServiceProvider genérico
    /// </summary>
    public static T? GetService<T>() where T : class
    {
        if (_serviceProvider == null)
        {
            throw new InvalidOperationException("ServiceProvider not initialized. Call ServiceLocator.SetServiceProvider() first.");
        }
        
        return _serviceProvider.GetService<T>();
    }
}
