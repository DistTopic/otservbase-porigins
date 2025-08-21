namespace Domain.Creatures.Player.Inventory;

public enum Slot : byte
{
    None = 0,
    Head = 1,
    Necklace = 2,
    Backpack = 3,
    Body = 4,
    Right = 5,
    Left = 6,
    Legs = 7,
    Feet = 8,
    Ring = 9,
    Ammo = 10,
    // Protocol 1098 extended slots (based on pokedashpota1.02_server and otclient-4.0b3)
    Purse = 11,      // InventorySlotPurse / CONST_SLOT_ORDER (pota)
    Info = 12,       // InventorySlotExt1 / CONST_SLOT_INFO (pota)
    Ext2 = 13,       // InventorySlotExt2
    Ext3 = 14,       // InventorySlotExt3  
    Ext4 = 15,       // InventorySlotExt4
    // Legacy slots for compatibility
    StoreInbox = 21,
    Depot = 22,
    TwoHanded = 23
}