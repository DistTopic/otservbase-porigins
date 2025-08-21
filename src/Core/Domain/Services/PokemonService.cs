using Domain.Common.Contracts.Services;
using Domain.Entities.Pokemon;
using Domain.Common.Enums;
using Domain.Entities.Database;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Domain.Services;

public class PokemonService : IPokemonService
{
    private readonly DbContext _context;
    private readonly Random _random;

    public PokemonService(DbContext context)
    {
        _context = context;
        _random = new Random();
    }

    public async Task<Domain.Entities.Pokemon.CapturedPokemon?> GetCapturedPokemon(string pokemonId)
    {
        return await GetCapturedPokemonAsync(pokemonId);
    }

    public async Task<Domain.Entities.Pokemon.CapturedPokemon?> GetCapturedPokemonAsync(string? pokemonId)
    {
        var pokemonEntity = await _context.Set<CapturedPokemonEntity>()
            .FirstOrDefaultAsync(cp => cp.Id == pokemonId);
        
        if (pokemonEntity == null) return null;
        
        return MapToDomain(pokemonEntity);
    }

    public async Task<List<CapturedPokemon>> GetPlayerPokemon(int playerId)
    {
        var capturedPokemon = await _context.Set<CapturedPokemonEntity>()
            .Where(cp => cp.PlayerId == playerId)
            .ToListAsync();

        return capturedPokemon.Select(MapToDomain).ToList();
    }

    public async Task<CapturedPokemon> CapturePokemon(int playerId, string speciesName, PokemonGender gender, int level = 1)
    {
        var species = await GetPokemonSpecies(speciesName);
        if (species == null)
        {
            // If species doesn't exist, create a default one dynamically
            species = await CreateDefaultSpecies(speciesName);
        }

        // Roll for ability
        var ability = await RollForAbility(speciesName);

        // Generate random IVs (0-31 for each stat)
        var pokemon = new CapturedPokemon
        {
            Id = Guid.NewGuid().ToString(),
            PlayerId = playerId,
            PokemonName = speciesName,
            Level = level,
            Gender = gender,
            Ability = ability?.Name ?? "Unknown",
            Nature = GenerateRandomNature(),
            IsShiny = RollForShiny(species.ShinyRate),
            
            // Generate random IVs
            IVHp = (byte)_random.Next(0, 32),
            IVAttack = (byte)_random.Next(0, 32),
            IVDefense = (byte)_random.Next(0, 32),
            IVSpecialAttack = (byte)_random.Next(0, 32),
            IVSpecialDefense = (byte)_random.Next(0, 32),
            IVSpeed = (byte)_random.Next(0, 32),
            
            // Set base looktype from species
            Looktype = (ushort?)species.Looktype,
            
            // Initialize other values
            Experience = 0,
            PokeballType = "masterball",
            CapturedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Set base stats from species
        pokemon.BaseHp = species.BaseHp;
        pokemon.BaseAttack = species.BaseAttack;
        pokemon.BaseDefense = species.BaseDefense;
        pokemon.BaseSpecialAttack = species.BaseSpecialAttack;
        pokemon.BaseSpecialDefense = species.BaseSpecialDefense;
        pokemon.BaseSpeed = species.BaseSpeed;

        // Calculate stats
        CalculateStats(pokemon, species);

        // Save to database
        var entity = MapToEntity(pokemon);
        _context.Set<CapturedPokemonEntity>().Add(entity);
        await _context.SaveChangesAsync();

        return pokemon;
    }

    /// <summary>
    /// Creates a default species for Pokemon that don't exist in database
    /// This allows for dynamic Pokemon creation while the system is being populated
    /// </summary>
    private async Task<PokemonSpecies> CreateDefaultSpecies(string speciesName)
    {
        var defaultSpecies = new PokemonSpeciesEntity
        {
            Name = speciesName,
            PokedexNumber = 999, // Default number for unknown Pokemon
            Type1 = "Normal",
            Type2 = null,
            BaseHp = 50,
            BaseAttack = 50,
            BaseDefense = 50,
            BaseSpecialAttack = 50,
            BaseSpecialDefense = 50,
            BaseSpeed = 50,
            CatchRate = 100,
            BaseExperience = 50,
            GrowthRate = "Medium Fast",
            Looktype = 2001, // Default looktype
            ShinyRate = 8192,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Set<PokemonSpeciesEntity>().Add(defaultSpecies);
        await _context.SaveChangesAsync();

        
        return MapSpeciesToDomain(defaultSpecies);
    }

    public async Task<bool> SetPokemonActive(string pokemonId, bool isActive)
    {
        var entity = await _context.Set<CapturedPokemonEntity>()
            .FirstOrDefaultAsync(p => p.Id == pokemonId);

        if (entity == null) return false;

        // If setting active, deactivate all other Pokemon for this player
        if (isActive)
        {
            var otherPokemon = await _context.Set<CapturedPokemonEntity>()
                .Where(p => p.PlayerId == entity.PlayerId && p.Id != pokemonId)
                .ToListAsync();

            foreach (var other in otherPokemon)
            {
                other.IsActive = false;
            }
        }

        entity.IsActive = isActive;
        entity.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ReleasePokemon(string pokemonId)
    {
        var entity = await _context.Set<CapturedPokemonEntity>()
            .FirstOrDefaultAsync(p => p.Id == pokemonId);

        if (entity == null) return false;

        _context.Set<CapturedPokemonEntity>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<CapturedPokemon> UpdatePokemon(CapturedPokemon pokemon)
    {
        var entity = await _context.Set<CapturedPokemonEntity>()
            .FirstOrDefaultAsync(p => p.Id == pokemon.Id);

        if (entity == null)
        {
            throw new ArgumentException($"Pokemon with ID '{pokemon.Id}' not found");
        }

        // Update entity with domain object data
        UpdateEntity(entity, pokemon);
        entity.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        return pokemon;
    }

    public async Task<PokemonSpecies?> GetPokemonSpecies(string name)
    {
        var entity = await _context.Set<PokemonSpeciesEntity>()
            .FirstOrDefaultAsync(s => s.Name.ToLower() == name.ToLower());

        return entity != null ? MapSpeciesToDomain(entity) : null;
    }

    public async Task<List<PokemonSpecies>> GetAllPokemonSpecies()
    {
        var entities = await _context.Set<PokemonSpeciesEntity>()
            .OrderBy(s => s.PokedexNumber)
            .ToListAsync();

        return entities.Select(MapSpeciesToDomain).ToList();
    }

    public async Task<PokemonAbility?> RollForAbility(string speciesName)
    {
        var abilities = await _context.Set<PokemonAbilityEntity>()
            .ToListAsync();

        if (!abilities.Any()) return null;

        // Por simplicidade, vamos escolher uma habilidade aleatória
        var randomAbility = abilities[_random.Next(abilities.Count)];
        
        return MapAbilityToDomain(randomAbility);
    }

    private PokemonNature GenerateRandomNature()
    {
        var natures = Enum.GetValues<PokemonNature>();
        return natures[_random.Next(natures.Length)];
    }

    private void CalculateStats(CapturedPokemon pokemon, PokemonSpecies species)
    {
        pokemon.HpStat = pokemon.CalculateStat(StatType.HP, species.BaseHp);
        pokemon.Attack = pokemon.CalculateStat(StatType.Attack, species.BaseAttack);
        pokemon.Defense = pokemon.CalculateStat(StatType.Defense, species.BaseDefense);
        pokemon.SpecialAttack = pokemon.CalculateStat(StatType.SpecialAttack, species.BaseSpecialAttack);
        pokemon.SpecialDefense = pokemon.CalculateStat(StatType.SpecialDefense, species.BaseSpecialDefense);
        pokemon.Speed = pokemon.CalculateStat(StatType.Speed, species.BaseSpeed);

        pokemon.MaxHealth = pokemon.HpStat;
        pokemon.CurrentHealth = pokemon.MaxHealth;
    }

    private bool RollForShiny(int shinyRate)
    {
        return _random.Next(1, shinyRate + 1) == 1;
    }

    private CapturedPokemon MapToDomain(CapturedPokemonEntity entity)
    {
        return new CapturedPokemon
        {
            Id = entity.Id,
            PlayerId = entity.PlayerId,
            PokemonName = entity.PokemonName,
            Nickname = entity.Nickname,
            Level = entity.Level,
            Experience = entity.Experience,
            CurrentHealth = entity.CurrentHealth,
            MaxHealth = entity.MaxHealth,
            Attack = entity.Attack,
            Defense = entity.Defense,
            SpecialAttack = entity.SpecialAttack,
            SpecialDefense = entity.SpecialDefense,
            Speed = entity.Speed,
            HpStat = entity.HpStat,
            IVAttack = entity.IVAttack,
            IVDefense = entity.IVDefense,
            IVSpecialAttack = entity.IVSpecialAttack,
            IVSpecialDefense = entity.IVSpecialDefense,
            IVSpeed = entity.IVSpeed,
            IVHp = entity.IVHp,
            EVAttack = entity.EVAttack,
            EVDefense = entity.EVDefense,
            EVSpecialAttack = entity.EVSpecialAttack,
            EVSpecialDefense = entity.EVSpecialDefense,
            EVSpeed = entity.EVSpeed,
            EVHp = entity.EVHp,
            Nature = Enum.Parse<PokemonNature>(entity.Nature),
            Ability = entity.Ability,
            Gender = (PokemonGender)entity.Gender,
            IsShiny = entity.IsShiny,
            Happiness = entity.Happiness,
            HeldItem1 = entity.HeldItem1,
            HeldItem2 = entity.HeldItem2,
            TmMove1 = entity.TmMove1,
            TmMove2 = entity.TmMove2,
            PokeballType = entity.PokeballType,
            IsActive = entity.IsActive,
            ExpiresAt = entity.ExpiresAt,
            Looktype = entity.Looktype,
            Aura = entity.Aura,
            Addon = entity.Addon,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            CapturedAt = entity.CapturedAt
        };
    }

    private CapturedPokemonEntity MapToEntity(CapturedPokemon pokemon)
    {
        return new CapturedPokemonEntity
        {
            Id = pokemon.Id,
            PlayerId = pokemon.PlayerId,
            PokemonName = pokemon.PokemonName,
            Nickname = pokemon.Nickname,
            Level = pokemon.Level,
            Experience = pokemon.Experience,
            CurrentHealth = pokemon.CurrentHealth,
            MaxHealth = pokemon.MaxHealth,
            Attack = pokemon.Attack,
            Defense = pokemon.Defense,
            SpecialAttack = pokemon.SpecialAttack,
            SpecialDefense = pokemon.SpecialDefense,
            Speed = pokemon.Speed,
            HpStat = pokemon.HpStat,
            IVAttack = pokemon.IVAttack,
            IVDefense = pokemon.IVDefense,
            IVSpecialAttack = pokemon.IVSpecialAttack,
            IVSpecialDefense = pokemon.IVSpecialDefense,
            IVSpeed = pokemon.IVSpeed,
            IVHp = pokemon.IVHp,
            EVAttack = pokemon.EVAttack,
            EVDefense = pokemon.EVDefense,
            EVSpecialAttack = pokemon.EVSpecialAttack,
            EVSpecialDefense = pokemon.EVSpecialDefense,
            EVSpeed = pokemon.EVSpeed,
            EVHp = pokemon.EVHp,
            Nature = pokemon.Nature.ToString(),
            Ability = pokemon.Ability,
            Gender = (byte)pokemon.Gender,
            IsShiny = pokemon.IsShiny,
            Happiness = pokemon.Happiness,
            HeldItem1 = pokemon.HeldItem1,
            HeldItem2 = pokemon.HeldItem2,
            TmMove1 = pokemon.TmMove1,
            TmMove2 = pokemon.TmMove2,
            PokeballType = pokemon.PokeballType,
            IsActive = pokemon.IsActive,
            ExpiresAt = pokemon.ExpiresAt,
            Looktype = pokemon.Looktype,
            Aura = pokemon.Aura,
            Addon = pokemon.Addon,
            CreatedAt = pokemon.CreatedAt,
            UpdatedAt = pokemon.UpdatedAt,
            CapturedAt = pokemon.CapturedAt
        };
    }

    private void UpdateEntity(CapturedPokemonEntity entity, CapturedPokemon pokemon)
    {
        entity.Nickname = pokemon.Nickname;
        entity.Level = pokemon.Level;
        entity.Experience = pokemon.Experience;
        entity.CurrentHealth = pokemon.CurrentHealth;
        entity.MaxHealth = pokemon.MaxHealth;
        entity.Attack = pokemon.Attack;
        entity.Defense = pokemon.Defense;
        entity.SpecialAttack = pokemon.SpecialAttack;
        entity.SpecialDefense = pokemon.SpecialDefense;
        entity.Speed = pokemon.Speed;
        entity.HpStat = pokemon.HpStat;
        entity.EVAttack = pokemon.EVAttack;
        entity.EVDefense = pokemon.EVDefense;
        entity.EVSpecialAttack = pokemon.EVSpecialAttack;
        entity.EVSpecialDefense = pokemon.EVSpecialDefense;
        entity.EVSpeed = pokemon.EVSpeed;
        entity.EVHp = pokemon.EVHp;
        entity.Nature = pokemon.Nature.ToString();
        entity.Ability = pokemon.Ability;
        entity.Happiness = pokemon.Happiness;
        entity.HeldItem1 = pokemon.HeldItem1;
        entity.HeldItem2 = pokemon.HeldItem2;
        entity.TmMove1 = pokemon.TmMove1;
        entity.TmMove2 = pokemon.TmMove2;
        entity.IsActive = pokemon.IsActive;
        entity.ExpiresAt = pokemon.ExpiresAt;
        entity.Looktype = pokemon.Looktype;
        entity.Aura = pokemon.Aura;
        entity.Addon = pokemon.Addon;
    }

    private PokemonSpecies MapSpeciesToDomain(PokemonSpeciesEntity entity)
    {
        return new PokemonSpecies
        {
            Id = entity.Id,
            Name = entity.Name,
            PokedexNumber = entity.PokedexNumber,
            Type1 = Enum.Parse<PokemonType>(entity.Type1),
            Type2 = entity.Type2 != null ? Enum.Parse<PokemonType>(entity.Type2) : null,
            BaseHp = entity.BaseHp,
            BaseAttack = entity.BaseAttack,
            BaseDefense = entity.BaseDefense,
            BaseSpecialAttack = entity.BaseSpecialAttack,
            BaseSpecialDefense = entity.BaseSpecialDefense,
            BaseSpeed = entity.BaseSpeed,
            CatchRate = entity.CatchRate,
            BaseExperience = entity.BaseExperience,
            GrowthRate = Enum.Parse<PokemonGrowthRate>(entity.GrowthRate.Replace(" ", "")),
            GenderRatio = entity.GenderRatio,
            ShinyRate = entity.ShinyRate,
            Looktype = entity.Looktype,
            AddonLooktype = entity.AddonLooktype,
            DefaultAura = entity.DefaultAura,
            Height = entity.Height,
            Weight = entity.Weight,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }

    private PokemonAbility MapAbilityToDomain(PokemonAbilityEntity entity)
    {
        return new PokemonAbility
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }
}
