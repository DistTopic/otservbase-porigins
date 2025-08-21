using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Services;
using Domain.Common.Contracts.World;
using Domain.Common.Location.Structs;

namespace Domain.Services;

/// <summary>
/// Simple Pokemon move service aligned with pokedashpota
/// </summary>
public class PokemonMoveService : IPokemonMoveService
{
    private readonly IMap _map;
    private readonly Dictionary<string, DateTime> _cooldowns = new();
    
    // Simple move database like pokedashpota
    private static readonly Dictionary<string, List<string>> _pokemonMoves = new()
    {
        // Bulbasaur line
        ["bulbasaur"] = new() { "tackle", "vine whip", "razor leaf", "sleep powder" },
        ["ivysaur"] = new() { "tackle", "vine whip", "razor leaf", "sleep powder", "leech seed", "poison gas" },
        ["venusaur"] = new() { "tackle", "vine whip", "razor leaf", "sleep powder", "leech seed", "poison gas", "leaf storm", "sludge wave" },
        
        // Charmander line
        ["charmander"] = new() { "scratch", "ember", "fire fang", "flamethrower" },
        ["charmeleon"] = new() { "scratch", "ember", "fire fang", "flamethrower", "fire blast" },
        ["charizard"] = new() { "scratch", "ember", "fire fang", "flamethrower", "fire blast", "wing attack", "dragon breath", "inferno" },
        
        // Squirtle line
        ["squirtle"] = new() { "tackle", "water gun", "bubble", "headbutt" },
        ["wartortle"] = new() { "tackle", "water gun", "bubble", "headbutt", "surf" },
        ["blastoise"] = new() { "tackle", "water gun", "bubble", "headbutt", "surf", "hydro cannon" },
        
        // Pikachu line
        ["pikachu"] = new() { "thunder shock", "quick attack", "thunder bolt", "thunder wave" },
        ["raichu"] = new() { "thunder shock", "quick attack", "thunder bolt", "thunder wave", "thunder", "electric storm" },
        
        // Other common Pokemon
        ["pidgey"] = new() { "quick attack", "gust", "sand attack", "wing attack" },
        ["pidgeotto"] = new() { "quick attack", "gust", "sand attack", "wing attack", "air cutter" },
        ["pidgeot"] = new() { "quick attack", "gust", "sand attack", "wing attack", "air cutter", "hyper beam" },
        
        ["geodude"] = new() { "tackle", "rock throw", "bulldoze", "sand attack" },
        ["graveler"] = new() { "tackle", "rock throw", "bulldoze", "sand attack", "rock slide" },
        ["golem"] = new() { "tackle", "rock throw", "bulldoze", "sand attack", "rock slide", "earthquake", "rollout" },
        
        ["abra"] = new() { "confusion", "psybeam", "psychic" },
        ["kadabra"] = new() { "confusion", "psybeam", "psychic", "future sight" },
        ["alakazam"] = new() { "confusion", "psybeam", "psychic", "future sight", "cosmic power", "prismatic laser" },
        
        ["machop"] = new() { "arm thrust", "triple punch", "headbutt", "strength" },
        ["machoke"] = new() { "arm thrust", "triple punch", "headbutt", "strength", "cross chop" },
        ["machamp"] = new() { "arm thrust", "triple punch", "headbutt", "strength", "cross chop", "dynamic punch" }
    };

    public PokemonMoveService(IMap map)
    {
        _map = map;
    }

    public IEnumerable<Domain.Pokemon.PokemonMove> GetAllMoves()
    {
        return new List<Domain.Pokemon.PokemonMove>();
    }

    public Domain.Pokemon.PokemonMove? GetMoveByName(string name)
    {
        return null;
    }

    public IEnumerable<Domain.Pokemon.PokemonMove> GetMovesByType(Domain.Pokemon.PokemonMoveType type)
    {
        return new List<Domain.Pokemon.PokemonMove>();
    }

    public IEnumerable<Domain.Pokemon.PokemonMove> GetMovesForPokemon(string pokemonName)
    {
        var name = pokemonName.ToLower().Replace(" ", "");
        if (!_pokemonMoves.ContainsKey(name))
            return new List<Domain.Pokemon.PokemonMove>();

        var moveNames = _pokemonMoves[name];
        var moves = new List<Domain.Pokemon.PokemonMove>();
        
        foreach (var moveName in moveNames)
        {
            moves.Add(new Domain.Pokemon.PokemonMove
            {
                Name = moveName,
                Type = Domain.Pokemon.PokemonMoveType.Normal,
                Category = Domain.Pokemon.PokemonMoveCategory.SingleTarget,
                AreaEffect = 1,
                BlockWalls = true,
                NeedDirection = false,
                CooldownSeconds = 3
            });
        }
        
        return moves;
    }

    public async Task<bool> ExecuteMove(ICombatActor attacker, Domain.Pokemon.PokemonMove move, ICombatActor? target = null)
    {
        try
        {
            // Simple move execution like pokedashpota
            // Just cast the spell name and let the existing spell system handle it
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool CanPokemonUseMove(string pokemonId, string moveName)
    {
        string cooldownKey = $"{pokemonId}_{moveName}";
        
        if (_cooldowns.ContainsKey(cooldownKey))
        {
            return DateTime.Now > _cooldowns[cooldownKey];
        }
        
        return true;
    }

    public double GetMoveCooldown(string pokemonId, string moveName)
    {
        string cooldownKey = $"{pokemonId}_{moveName}";
        
        if (_cooldowns.ContainsKey(cooldownKey))
        {
            var timeLeft = (_cooldowns[cooldownKey] - DateTime.Now).TotalSeconds;
            return Math.Max(0, timeLeft);
        }
        
        return 0;
    }

    public void ClearPokemonCooldowns(string pokemonId)
    {
        var keysToRemove = _cooldowns.Keys.Where(k => k.StartsWith($"{pokemonId}_")).ToList();
        foreach (var key in keysToRemove)
        {
            _cooldowns.Remove(key);
        }
    }
    
    // Method to set cooldown when move is used
    private void SetMoveCooldown(string pokemonId, string moveName, int seconds = 3)
    {
        string cooldownKey = $"{pokemonId}_{moveName}";
        _cooldowns[cooldownKey] = DateTime.Now.AddSeconds(seconds);
    }
}
