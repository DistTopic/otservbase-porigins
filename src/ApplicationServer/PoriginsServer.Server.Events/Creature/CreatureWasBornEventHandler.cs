using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.World;
using Domain.Common.Location.Structs;

namespace PoriginsServer.Server.Events.Creature;

public class CreatureWasBornEventHandler(IMap map, ICreatureGameInstance creatureGameInstance)
{
    public void Execute(IMonster monster, Location location)
    {
        creatureGameInstance.Add(monster);
        map.PlaceCreature(monster);
    }
}