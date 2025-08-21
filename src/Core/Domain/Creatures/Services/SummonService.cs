using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Services;
using Domain.Common.Contracts.World;
using Domain.Common.Contracts.World.Tiles;
using Domain.Common.Location;
using Domain.Creatures.Monster.Summon;
using Serilog;

namespace Domain.Creatures.Services;

public class SummonService : ISummonService
{
    private readonly ICreatureFactory _creatureFactory;
    private readonly ILogger _logger;
    private readonly IMap _map;

    public SummonService(ICreatureFactory creatureFactory, IMap map, ILogger logger)
    {
        _creatureFactory = creatureFactory;
        _map = map;
        _logger = logger;
    }

    public IMonster Summon(ICreature master, string summonName)
    {
        if (_creatureFactory.CreateSummon(summonName, master) is not Summon summon)
        {
            _logger.Error("Summon with name: {SummonName} does not exists", summonName);
            return null;
        }

        foreach (var neighbour in master.Location.Neighbours)
            if (_map[neighbour] is IDynamicTile { HasCreature: false } toTile &&
                !toTile.HasFlag(TileFlags.Unpassable) && !toTile.HasTeleport(out _))
            {
                summon.Born(toTile.Location);
                return summon;
            }

        return null;
    }
}