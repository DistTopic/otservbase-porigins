namespace Domain.Pokemon;

/// <summary>
/// Manages cooldowns for Pokemon moves to prevent spam
/// </summary>
public class PokemonMoveCooldownManager
{
    private readonly Dictionary<string, Dictionary<string, DateTime>> _cooldowns = new();
    
    /// <summary>
    /// Checks if a Pokemon can use a specific move (not on cooldown)
    /// </summary>
    public bool CanUseMove(string pokemonId, string moveName)
    {
        if (!_cooldowns.TryGetValue(pokemonId, out var pokemonCooldowns))
        {
            return true;
        }
        
        if (!pokemonCooldowns.TryGetValue(moveName, out var lastUsed))
        {
            return true;
        }
        
        // Default cooldown of 3 seconds for all moves
        var cooldownSeconds = 3;
        
        var timeSinceLastUse = DateTime.UtcNow - lastUsed;
        return timeSinceLastUse.TotalSeconds >= cooldownSeconds;
    }
    
    /// <summary>
    /// Sets a move on cooldown for a Pokemon
    /// </summary>
    public void SetMoveCooldown(string pokemonId, string moveName)
    {
        if (!_cooldowns.ContainsKey(pokemonId))
        {
            _cooldowns[pokemonId] = new Dictionary<string, DateTime>();
        }
        
        _cooldowns[pokemonId][moveName] = DateTime.UtcNow;
    }
    
    /// <summary>
    /// Gets remaining cooldown time for a move in seconds
    /// </summary>
    public double GetRemainingCooldown(string pokemonId, string moveName)
    {
        if (!_cooldowns.TryGetValue(pokemonId, out var pokemonCooldowns))
        {
            return 0;
        }
        
        if (!pokemonCooldowns.TryGetValue(moveName, out var lastUsed))
        {
            return 0;
        }
        
        // Default cooldown of 3 seconds for all moves
        var cooldownSeconds = 3;
        
        var timeSinceLastUse = DateTime.UtcNow - lastUsed;
        var remaining = cooldownSeconds - timeSinceLastUse.TotalSeconds;
        
        return Math.Max(0, remaining);
    }
    
    /// <summary>
    /// Clears all cooldowns for a Pokemon (when it dies or is recalled)
    /// </summary>
    public void ClearPokemonCooldowns(string pokemonId)
    {
        _cooldowns.Remove(pokemonId);
    }
    
    /// <summary>
    /// Clears old cooldowns to prevent memory leaks
    /// </summary>
    public void CleanupExpiredCooldowns()
    {
        var now = DateTime.UtcNow;
        var pokemonsToRemove = new List<string>();
        
        foreach (var pokemonEntry in _cooldowns)
        {
            var movesToRemove = new List<string>();
            
            foreach (var moveEntry in pokemonEntry.Value)
            {
                // Use default cooldown of 3 seconds for cleanup
                var cooldownSeconds = 3;
                var timeSinceLastUse = now - moveEntry.Value;
                if (timeSinceLastUse.TotalSeconds >= cooldownSeconds + 300) // 5 minutes buffer
                {
                    movesToRemove.Add(moveEntry.Key);
                }
            }
            
            foreach (var moveToRemove in movesToRemove)
            {
                pokemonEntry.Value.Remove(moveToRemove);
            }
            
            if (pokemonEntry.Value.Count == 0)
            {
                pokemonsToRemove.Add(pokemonEntry.Key);
            }
        }
        
        foreach (var pokemonToRemove in pokemonsToRemove)
        {
            _cooldowns.Remove(pokemonToRemove);
        }
    }
}
