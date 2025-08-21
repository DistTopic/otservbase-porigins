using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Services;
using Domain.Common.Enums;
using Domain.Models.Players;
using System.Text;

namespace Application.Commands.Pokemon;

/// <summary>
/// Command to list available moves for a Pokemon
/// </summary>
public class PokemonMovesCommand
{
    private readonly IPokemonMoveService _pokemonMoveService;
    
    public PokemonMovesCommand(IPokemonMoveService pokemonMoveService)
    {
        _pokemonMoveService = pokemonMoveService;
    }
    
    public bool Execute(IPlayer player, string[] args)
    {
        try
        {
            // Check if player has a summoned Pokemon
            var summonedPokemon = GetPlayerSummonedPokemon(player);
            if (summonedPokemon == null)
            {
                player.SendTextMessage(TextType.ServerInfo, "You need to summon a Pokemon first to see its moves.");
                return false;
            }
            
            // Get Pokemon name from the summoned creature
            string pokemonName = summonedPokemon.Name.ToLower().Replace(" ", "");
            
            // Get available moves for this Pokemon
            var availableMoves = _pokemonMoveService.GetMovesForPokemon(pokemonName).ToList();
            
            if (!availableMoves.Any())
            {
                player.SendTextMessage(TextType.ServerInfo, $"No moves found for {summonedPokemon.Name}.");
                return false;
            }
            
            // Build moves list message using markdown table
            var sb = new StringBuilder();
            sb.AppendLine($"**Available moves for {summonedPokemon.Name}:**");
            sb.AppendLine();
            sb.AppendLine("| Move Name | Type | Category | Cooldown | Status |");
            sb.AppendLine("|-----------|------|----------|----------|--------|");
            
            foreach (var move in availableMoves.OrderBy(m => m.Type))
            {
                string pokemonId = summonedPokemon.CreatureId.ToString();
                double cooldown = _pokemonMoveService.GetMoveCooldown(pokemonId, move.Name);
                
                string statusText;
                string statusColor;
                
                if (cooldown > 0)
                {
                    statusText = $"On cooldown ({cooldown:F1}s)";
                    statusColor = "red";
                }
                else
                {
                    statusText = "Ready";
                    statusColor = "green";
                }
                
                sb.AppendLine($"| {move.Name} | {move.Type} | {move.Category} | {move.CooldownSeconds}s | <span style=\"color: {statusColor}\">{statusText}</span> |");
            }
            
            sb.AppendLine();
            sb.AppendLine("**Usage:** !pokemonmove <move_name> [target_name] to use a move");
            
            player.SendTextMessage(TextType.ServerInfo, sb.ToString());
            return true;
        }
        catch (Exception ex)
        {
            player.SendTextMessage(TextType.ServerInfo, $"Error listing Pokemon moves: {ex.Message}");
            return false;
        }
    }
    
    private IMonster? GetPlayerSummonedPokemon(IPlayer player)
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

/// <summary>
/// Command to use a Pokemon move
/// </summary>
public class PokemonMoveCommand
{
    private readonly IPokemonMoveService _pokemonMoveService;
    
    public PokemonMoveCommand(IPokemonMoveService pokemonMoveService)
    {
        _pokemonMoveService = pokemonMoveService;
    }
    
    public async Task<bool> Execute(IPlayer player, string[] args)
    {
        try
        {
            if (args.Length < 1)
            {
                player.SendTextMessage(TextType.ServerInfo, "Usage: !pokemonmove <move_name> [target_name]");
                return false;
            }
            
            // Check if player has a summoned Pokemon
            var summonedPokemon = GetPlayerSummonedPokemon(player);
            if (summonedPokemon == null)
            {
                player.SendTextMessage(TextType.ServerInfo, "You need to summon a Pokemon first to use moves.");
                return false;
            }
            
            // Get move name
            string moveName = string.Join(" ", args[0..^(args.Length > 1 ? 1 : 0)]).ToLower();
            
            // Find the move
            var move = _pokemonMoveService.GetMoveByName(moveName);
            if (move == null)
            {
                player.SendTextMessage(TextType.ServerInfo, $"Move '{moveName}' not found.");
                return false;
            }
            
            // Check if Pokemon can learn this move
            string pokemonName = summonedPokemon.Name.ToLower().Replace(" ", "");
            var availableMoves = _pokemonMoveService.GetMovesForPokemon(pokemonName);
            if (!availableMoves.Any(m => m.Name.Equals(moveName, StringComparison.OrdinalIgnoreCase)))
            {
                player.SendTextMessage(TextType.ServerInfo, $"{summonedPokemon.Name} cannot learn {move.Name}.");
                return false;
            }
            
            // Check cooldown
            string pokemonId = summonedPokemon.CreatureId.ToString();
            if (!_pokemonMoveService.CanPokemonUseMove(pokemonId, move.Name))
            {
                double cooldown = _pokemonMoveService.GetMoveCooldown(pokemonId, move.Name);
                player.SendTextMessage(TextType.ServerInfo, $"{move.Name} is on cooldown for {cooldown:F1} more seconds.");
                return false;
            }
            
            // Find target if specified
            ICombatActor? target = null;
            if (args.Length > 1)
            {
                string targetName = args[^1];
                target = FindTarget(player, targetName);
                
                if (target == null)
                {
                    player.SendTextMessage(TextType.ServerInfo, $"Target '{targetName}' not found.");
                    return false;
                }
            }
            
            // Check if move requires target
            if (RequiresTarget(move) && target == null)
            {
                player.SendTextMessage(TextType.ServerInfo, $"{move.Name} requires a target. Usage: !pokemonmove {move.Name} <target_name>");
                return false;
            }
            
            // Execute the move
            bool success = await _pokemonMoveService.ExecuteMove(summonedPokemon, move, target);
            
            if (success)
            {
                if (target != null)
                {
                    player.SendTextMessage(TextType.ServerInfo, $"{summonedPokemon.Name} used {move.Name} on {target.Name}!");
                }
                else
                {
                    player.SendTextMessage(TextType.ServerInfo, $"{summonedPokemon.Name} used {move.Name}!");
                }
            }
            else
            {
                player.SendTextMessage(TextType.ServerInfo, $"Failed to use {move.Name}.");
            }
            
            return success;
        }
        catch (Exception ex)
        {
            player.SendTextMessage(TextType.ServerInfo, $"Error using Pokemon move: {ex.Message}");
            return false;
        }
    }
    
    private IMonster? GetPlayerSummonedPokemon(IPlayer player)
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
    
    private ICombatActor? FindTarget(IPlayer player, string targetName)
    {
        try
        {
            // First check if target is a player
            // This would need to be implemented based on the server's player lookup system
            
            // Then check creatures around the player
            var tile = player.Tile;
            if (tile != null)
            {
                // Check creatures on nearby tiles in a radius
                for (int x = -5; x <= 5; x++)
                {
                    for (int y = -5; y <= 5; y++)
                    {
                        var checkLocation = new Domain.Common.Location.Structs.Location(
                            (ushort)(player.Location.X + x),
                            (ushort)(player.Location.Y + y),
                            player.Location.Z);
                            
                        // This would need map access to check tiles
                        // For now, return null to indicate target system needs implementation
                    }
                }
            }
            
            return null;
        }
        catch (Exception)
        {
            return null;
        }
    }
    
    private bool RequiresTarget(Domain.Pokemon.PokemonMove move)
    {
        // Single target moves require a target
        return move.Category == Domain.Pokemon.PokemonMoveCategory.SingleTarget ||
               move.Category == Domain.Pokemon.PokemonMoveCategory.SingleTargetWeak ||
               move.Category == Domain.Pokemon.PokemonMoveCategory.SingleTargetStrong;
    }
}
