using Domain.Common.Contracts.Creatures;
using Domain.Pokemon;

namespace Domain.Common.Contracts.Services;

/// <summary>
/// Service for managing Pokemon moves and attacks
/// </summary>
public interface IPokemonMoveService
{
    /// <summary>
    /// Gets all available Pokemon moves
    /// </summary>
    IEnumerable<PokemonMove> GetAllMoves();
    
    /// <summary>
    /// Gets a Pokemon move by name
    /// </summary>
    PokemonMove? GetMoveByName(string name);
    
    /// <summary>
    /// Gets moves by type
    /// </summary>
    IEnumerable<PokemonMove> GetMovesByType(PokemonMoveType type);
    
    /// <summary>
    /// Gets moves that a specific Pokemon can learn
    /// </summary>
    IEnumerable<PokemonMove> GetMovesForPokemon(string pokemonName);
    
    /// <summary>
    /// Executes a Pokemon move
    /// </summary>
    Task<bool> ExecuteMove(ICombatActor attacker, PokemonMove move, ICombatActor? target = null);
    
    /// <summary>
    /// Checks if a Pokemon can use a specific move (not on cooldown)
    /// </summary>
    bool CanPokemonUseMove(string pokemonId, string moveName);
    
    /// <summary>
    /// Gets remaining cooldown time for a move in seconds
    /// </summary>
    double GetMoveCooldown(string pokemonId, string moveName);
    
    /// <summary>
    /// Clears all cooldowns for a Pokemon
    /// </summary>
    void ClearPokemonCooldowns(string pokemonId);
}
