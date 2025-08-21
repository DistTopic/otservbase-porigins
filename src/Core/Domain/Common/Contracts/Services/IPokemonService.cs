using Domain.Entities.Pokemon;
using Domain.Common.Enums;

namespace Domain.Common.Contracts.Services;

public interface IPokemonService
{
    Task<CapturedPokemon?> GetCapturedPokemon(string pokemonId);
    Task<List<CapturedPokemon>> GetPlayerPokemon(int playerId);
    Task<CapturedPokemon> CapturePokemon(int playerId, string speciesName, PokemonGender gender, int level = 1);
    Task<bool> SetPokemonActive(string pokemonId, bool isActive);
    Task<bool> ReleasePokemon(string pokemonId);
    Task<CapturedPokemon> UpdatePokemon(CapturedPokemon pokemon);
    Task<PokemonSpecies?> GetPokemonSpecies(string name);
    Task<List<PokemonSpecies>> GetAllPokemonSpecies();
    Task<PokemonAbility?> RollForAbility(string speciesName);
}
