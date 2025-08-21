using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.World.Tiles;
using Domain.Common.Location.Structs;
using Domain.Creatures.Player.Inventory;
using PoriginsServer.Scripts.LuaJIT.Enums;

namespace PoriginsServer.Scripts.LuaJIT.Interfaces;

public interface IMoveEvents
{
    public void Clear();
    bool RegisterLuaItemEvent(MoveEvent moveEvent);
    bool RegisterLuaEvent(MoveEvent moveEvent);
    MoveEvent GetEvent(IItem item, MoveEventType eventType);
    MoveEvent GetEvent(Location location, MoveEventType eventType);
    void OnItemMove(IItem item, ITile tile, bool isAdd);
    void OnCreatureMove(ICreature creature, Location fromLocation, Location toLocation);
    bool? OnEquipItem(IPlayer player, IItem item, Slot slot, bool isChecks);
    bool? OnDeEquipItem(IPlayer player, IItem item, Slot slot, bool isChecks);

    #region Functions

    bool StepIn(ICreature creature, IItem item, Location fromLocation, Location toLocation);

    bool StepOut(ICreature creature, IItem item, Location fromLocation, Location toLocation);

    bool AddItem(IItem item, Location position, IItem tileitem = null);

    bool RemoveItem(IItem item, Location position, IItem tileitem = null);

    #endregion
}