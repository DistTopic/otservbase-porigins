using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.World;
using Domain.Common.Helpers;
using Domain.Creatures.Npcs;
using Domain.Creatures.Npcs.Shop;
using Domain.Creatures.Player.Outfit;
using Serilog;

namespace Domain.Creatures.Factories;

public class NpcFactory : INpcFactory
{
    private readonly ICoinTypeStore _coinTypeStore;
    private readonly IItemFactory _itemFactory;
    private readonly ILogger _logger;
    private readonly IMapTool _mapTool;
    private readonly INpcTypeStore _npcStore;

    public NpcFactory(
        ILogger logger,
        IItemFactory itemFactory,
        INpcTypeStore npcStore,
        ICoinTypeStore coinTypeStore,
        IMapTool mapTool)
    {
        _logger = logger;
        _itemFactory = itemFactory;
        _npcStore = npcStore;
        _coinTypeStore = coinTypeStore;
        _mapTool = mapTool;
        Instance = this;
    }

    public static INpcFactory Instance { get; private set; }

    public INpc Create(string name, ISpawnPoint spawn = null)
    {
        var npcType = _npcStore.Get(name);
        if (npcType is null)
        {
            _logger.Warning("Given npc name: {Name} is not loaded", name);
            return null;
        }

        var outfit = BuildOutfit(npcType);

        if (npcType.ShopItems?.Count > 0)
            return new ShopperNpc(npcType, _mapTool, spawn, outfit, npcType.MaxHealth)
            {
                CreateNewItem = _itemFactory.Create,
                CoinTypeMapFunc = () => _coinTypeStore.Map
            };

        if (npcType.IsCSharpScript)
        {
            var className = npcType.Script.Replace(".cs", string.Empty);

            var type = GameAssemblyCache.Cache
                .FirstOrDefault(x => x.Name.Equals(className) || (x.FullName?.Equals(className) ?? false));

            if (type is not null &&
                Activator.CreateInstance(type, npcType, _mapTool, spawn, outfit, npcType.MaxHealth) is INpc instance)
                return instance;
        }

        return new Npc(npcType, _mapTool, spawn, outfit, npcType.MaxHealth);
    }

    private static Outfit BuildOutfit(INpcType npcType)
    {
        if (npcType?.Look is null) return new Outfit();

        return new Outfit
        {
            Addon = npcType.Look.TryGetValue(LookType.Addon, out var addon) ? (byte)addon : default,
            LookType = npcType.Look.TryGetValue(LookType.Type, out var type) ? type : default,
            Body = npcType.Look.TryGetValue(LookType.Body, out var body) ? (byte)body : default,
            Feet = npcType.Look.TryGetValue(LookType.Feet, out var feet) ? (byte)feet : default,
            Head = npcType.Look.TryGetValue(LookType.Head, out var head) ? (byte)head : default,
            Legs = npcType.Look.TryGetValue(LookType.Legs, out var legs) ? (byte)legs : default
        };
    }
}