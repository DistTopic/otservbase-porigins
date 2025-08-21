using System;
using System.Linq;
using System.Threading.Tasks;
using Domain.Chat;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Services;
using Domain.Common.Enums;
using Domain.Spells;
using PoriginsServer.Networking.Packets.Incoming;
using PoriginsServer.Networking.Packets.Outgoing;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Commands;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Common.Contracts.Scripts;

namespace PoriginsServer.Server.Commands.Player;

public class PlayerSayCommand(
    IGameServer game,
    IChatChannelStore chatChannelStore,
    IScriptManager scriptManager,
    SpellService spellService,
    SpellListManager spellListManager,
    IPokemonMoveService pokemonMoveService)
    : ICommand
{
    public async void Execute(IPlayer player, IConnection connection, PlayerSayPacket playerSayPacket)
    {
        if (string.IsNullOrWhiteSpace(playerSayPacket.Message) ||
            (playerSayPacket.Message?.Length ?? 0) > 255) return;
        if ((playerSayPacket.Receiver?.Length ?? 0) > 30) return;

        var message = playerSayPacket.Message?.Trim();

        // Check for Pokemon commands first (only m1-m12 like pokedashpota)
        if (!string.IsNullOrEmpty(message) && message.StartsWith("m"))
        {
            var handled = await HandlePokemonCommands(player, message);
            if (handled) return;
        }

        if (scriptManager.TalkActions.Say(player, playerSayPacket.TalkType, message))
            return;

        //cast spell;
        if (spellListManager.TryGetInstantSpell(message?.Trim(), out var spell))
        {
            spellService.Cast(player, null, spell, false);
            return;
        }

        //if (player.CastSpell(message)) return;

        switch (playerSayPacket.TalkType)
        {
            case SpeechType.None:
                break;
            case SpeechType.Say:
                player.Say(playerSayPacket.Message, playerSayPacket.TalkType);
                break;
            case SpeechType.Whisper:
                break;
            case SpeechType.Yell:
                break;
            case SpeechType.PrivatePlayerToNpc:
                SendMessageToNpc(player, playerSayPacket, message);
                break;
            case SpeechType.PrivateNpcToPlayer:
                break;

            case SpeechType.ChannelOrange:
            case SpeechType.ChannelRed1:
            case SpeechType.ChannelYellow:
            case SpeechType.ChannelManager:
                SendMessageToChannel(player, playerSayPacket.ChannelId, message);
                break;

            case SpeechType.PrivateFrom:
            case SpeechType.PrivateRedFrom:
                SendMessageToPlayer(player, connection, playerSayPacket, message);
                break;
            case SpeechType.MonsterSay:
                break;
            case SpeechType.MonsterYell:
                break;
        }
    }

    private void SendMessageToPlayer(IPlayer player, IConnection connection, PlayerSayPacket playerSayPacket,
        string message)
    {
        if (string.IsNullOrWhiteSpace(playerSayPacket.Receiver) ||
            !game.CreatureManager.TryGetPlayer(playerSayPacket.Receiver, out var receiver))
        {
            connection.OutgoingPackets.Enqueue(new TextMessagePacket("A player with this name is not online.",
                TextMessageOutgoingType.Small));
            connection.Send();
            return;
        }

        player.SendMessageTo(receiver, playerSayPacket.TalkType, message);
    }

    private void SendMessageToNpc(IPlayer player, PlayerSayPacket playerSayPacket, string message)
    {
        foreach (var creature in game.Map.GetCreaturesAtPositionZone(player.Location))
            if (creature is INpc npc)
            {
                npc.Hear(player, playerSayPacket.TalkType, message);
                return;
            }
    }

    private void SendMessageToChannel(IPlayer player, ushort channelId, string message)
    {
        var channel = chatChannelStore.Get(channelId);

        if (channel is null) channel = player.Channels.PrivateChannels.FirstOrDefault(x => x.Id == channelId);

        if (channel is null) return;

        player.Channels.SendMessage(channel, message);
    }
    
    private async Task<bool> HandlePokemonCommands(IPlayer player, string message)
    {
        try
        {
            // Only handle move commands (m1-m12) exactly like pokedashpota
            var command = message.ToLower();
            
            // Handle Pokemon move commands (m1-m12)
            if (command.StartsWith("m") && command.Length >= 2)
            {
                var moveNumberStr = command.Substring(1);
                if (int.TryParse(moveNumberStr, out int moveNumber) && moveNumber >= 1 && moveNumber <= 12)
                {
                    return await ExecutePokemonMove(player, moveNumber);
                }
            }
            
            return false;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
    
    private async Task<bool> ExecutePokemonMove(IPlayer player, int moveSlot)
    {
        try
        {
            // Check if player has a summoned Pokemon
            var summonedPokemon = GetPlayerSummonedPokemon(player);
            if (summonedPokemon == null)
            {
                player.Say("Sorry, not possible. You need a summon to conjure spells.", SpeechType.PrivateNpcToPlayer);
                return false;
            }
            
            // Check if in protection zone (like pokedashpota)
            // This would need to be implemented based on the tile system
            
            // Get Pokemon available moves
            string pokemonName = summonedPokemon.Name.ToLower().Replace(" ", "");
            var availableMoves = pokemonMoveService.GetMovesForPokemon(pokemonName).ToList();
            
            if (moveSlot > availableMoves.Count)
            {
                player.Say("Sorry, not possible.", SpeechType.PrivateNpcToPlayer);
                return false;
            }
            
            var move = availableMoves[moveSlot - 1]; // Convert to 0-based index
            
            // Check cooldown (like pokedashpota checkMoveExhaustion)
            string pokemonId = summonedPokemon.CreatureId.ToString();
            if (!pokemonMoveService.CanPokemonUseMove(pokemonId, move.Name))
            {
                double cooldown = pokemonMoveService.GetMoveCooldown(pokemonId, move.Name);
                player.Say($"You must wait {Math.Ceiling(cooldown)} seconds to use this move again", SpeechType.PrivateNpcToPlayer);
                return false;
            }
            
            // Execute the move
            bool success = await pokemonMoveService.ExecuteMove(summonedPokemon, move, null);
            
            if (success)
            {
                // Send message exactly like pokedashpota: "PokemonName, use MoveName!"
                player.Say($"{summonedPokemon.Name}, use {move.Name}!", Domain.Chat.SpeechType.MonsterSay);
            }
            else
            {
                player.Say("Sorry, not possible.", SpeechType.PrivateNpcToPlayer);
            }
            
            return success;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
    
    private Domain.Common.Contracts.Creatures.IMonster? GetPlayerSummonedPokemon(IPlayer player)
    {
        // Check if player has any summoned creatures
        var summons = player.Summons;
        if (summons?.Any() == true)
        {
            // Return the first summoned creature (assuming it's a Pokemon)
            return summons.FirstOrDefault();
        }
        
        return null;
    }
}
