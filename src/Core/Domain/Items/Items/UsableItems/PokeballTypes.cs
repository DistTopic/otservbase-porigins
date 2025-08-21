#nullable enable
using System.Collections.Generic;

namespace Domain.Items.Items.UsableItems;

public enum PokeballType
{
    MasterBall,
    UltraBall,
    SuperBall,
    GreatBall,
    PokeBall
}

public enum PokeballState
{
    Empty,       // Pokeball vazia - pode capturar
    UsedOn,      // Pokeball com Pokemon dentro - pode summonar
    UsedOff      // Pokeball com Pokemon fora - pode retornar
}

public class PokeballConfig
{
    public ushort EmptyId { get; set; }
    public ushort UsedOnId { get; set; }
    public ushort UsedOffId { get; set; }
    public ushort EffectFail { get; set; }
    public ushort EffectSucceed { get; set; }
    public ushort Missile { get; set; }
    public ushort EffectRelease { get; set; }
    public float ChanceMultiplier { get; set; }
}

public static class PokeballConfigs
{
    public static readonly Dictionary<PokeballType, PokeballConfig> Configs = new()
    {
        [PokeballType.MasterBall] = new()
        {
            EmptyId = 2389,      // Nossa Master Ball vazia
            UsedOnId = 2390,     // Master Ball com Pokemon dentro (precisamos criar)
            UsedOffId = 2391,    // Master Ball com Pokemon fora (precisamos criar)
            EffectFail = 734,
            EffectSucceed = 735,
            Missile = 55,
            EffectRelease = 308,
            ChanceMultiplier = 10.0f
        }
        // Aqui podemos adicionar outras pokeballs mais tarde
    };

    public static PokeballType? GetPokeballType(ushort itemId)
    {
        foreach (var kvp in Configs)
        {
            var config = kvp.Value;
            if (config.EmptyId == itemId || config.UsedOnId == itemId || config.UsedOffId == itemId)
                return kvp.Key;
        }
        return null;
    }

    public static PokeballState? GetPokeballState(ushort itemId)
    {
        foreach (var config in Configs.Values)
        {
            if (config.EmptyId == itemId) return PokeballState.Empty;
            if (config.UsedOnId == itemId) return PokeballState.UsedOn;
            if (config.UsedOffId == itemId) return PokeballState.UsedOff;
        }
        return null;
    }

    public static PokeballConfig? GetConfig(PokeballType type)
    {
        return Configs.TryGetValue(type, out var config) ? config : null;
    }
}
