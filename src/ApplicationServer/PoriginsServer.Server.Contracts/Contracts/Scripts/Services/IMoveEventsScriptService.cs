using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.World.Tiles;
using Domain.Common.Location.Structs;
using Domain.Creatures.Player.Inventory;

namespace PoriginsServer.Server.Common.Contracts.Scripts.Services;

public interface IMoveEventsScriptService
{
    void ItemMove(IItem item, ITile tile, bool isAdd);
    void CreatureMove(ICreature creature, Location fromLocation, Location toLocation);
    bool? EquipItem(IPlayer player, IItem item, Slot slot, bool isChecks);
    bool? DeEquipItem(IPlayer player, IItem item, Slot slot, bool isChecks);
}