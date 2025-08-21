using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.World.Tiles;
using Domain.Common.Location.Structs;
using Domain.Creatures.Player.Inventory;
using PoriginsServer.Scripts.LuaJIT.Interfaces;
using PoriginsServer.Server.Common.Contracts.Scripts.Services;

namespace PoriginsServer.Scripts.LuaJIT.ScriptServices;

public class LuaMoveEventsScriptService(IMoveEvents moveEvents) : IMoveEventsScriptService
{
    #region Public Methods

    public void CreatureMove(ICreature creature, Location fromLocation, Location toLocation)
    {
        moveEvents.OnCreatureMove(creature, fromLocation, toLocation);
    }

    public void ItemMove(IItem item, ITile tile, bool isAdd)
    {
        moveEvents.OnItemMove(item, tile, isAdd);
    }

    public bool? EquipItem(IPlayer player, IItem item, Slot slot, bool isChecks)
    {
        return moveEvents.OnEquipItem(player, item, slot, isChecks);
    }

    public bool? DeEquipItem(IPlayer player, IItem item, Slot slot, bool isChecks)
    {
        return moveEvents.OnDeEquipItem(player, item, slot, isChecks);
    }

    #endregion
}