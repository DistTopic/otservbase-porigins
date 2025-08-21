using Domain.Common.Contracts;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Infrastructure;
using Domain.Items.Factories;
using Domain.World.Map;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Creatures.Events.Player;

public class PlayerLoggedOutEventHandler : IGameEventHandler
{
    private readonly IChatChannelStore _chatChannelStore;
    private readonly ILogger<PlayerLoggedOutEventHandler> _logger;

    public PlayerLoggedOutEventHandler(IChatChannelStore chatChannelStore, ILogger<PlayerLoggedOutEventHandler> logger)
    {
        _chatChannelStore = chatChannelStore;
        _logger = logger;
    }

    public void Execute(IPlayer player)
    {
        ExitChannels(player);
        RecallPokemonSummons(player);
    }

    private void ExitChannels(IPlayer player)
    {
        foreach (var channel in _chatChannelStore.All.Where(x => x.HasUser(player)))
            player.Channels.ExitChannel(channel);

        if (player.Channels.PersonalChannels is not null)
            foreach (var channel in player.Channels.PersonalChannels)
                player.Channels.ExitChannel(channel);

        if (player.Channels.PrivateChannels is not { } privateChatChannels) return;
        {
            foreach (var channel in privateChatChannels)
                player.Channels.ExitChannel(channel);
        }
    }

    private void RecallPokemonSummons(IPlayer player)
    {
        try
        {
            var summonsToRecall = player.Summons.ToList();
            
            foreach (var summon in summonsToRecall)
            {
                try
                {
                    // Fallback to direct map removal since we can't reference Server layer from Domain
                    // The main GameCreatureManager fixes are already in place for the server layer
                    Map.Instance.RemoveCreature(summon);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[ERROR] PlayerLoggedOut: Error processing summon {SummonName}", summon.Name);
                    
                    try
                    {
                        player.Summons.Remove(summon);
                    }
                    catch (Exception ex2)
                    {
                        _logger.LogError(ex2, "[ERROR] PlayerLoggedOut: Failed to force remove summon");
                    }
                }
            }
            
            if (player.Summons.Count > 0)
            {
                try
                {
                    player.Summons.Clear();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[ERROR] PlayerLoggedOut: Failed to force clear summons");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[ERROR] PlayerLoggedOut: Error recalling Pokemon summons");
            
            try
            {
                player.Summons.Clear();
            }
            catch (Exception ex2)
            {
                _logger.LogError(ex2, "[CRITICAL] PlayerLoggedOut: Emergency cleanup failed");
            }
        }
    }
}