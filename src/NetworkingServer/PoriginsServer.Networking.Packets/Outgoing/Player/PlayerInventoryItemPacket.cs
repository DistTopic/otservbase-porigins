using Domain.Common.Contracts.Creatures;
using Domain.Creatures.Player.Inventory;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Outgoing.Player;

public class PlayerInventoryItemPacket : OutgoingPacket
{
    private readonly IInventory inventory;
    private readonly Slot slot;

    public PlayerInventoryItemPacket(IInventory inventory, Slot slot)
    {
        this.inventory = inventory;
        this.slot = slot;
    }

    public required bool ShowItemDescription { get; init; }

    public override void WriteToMessage(INetworkMessage message)
    {
        if (inventory[slot] == null)
        {
            message.AddByte((byte)GameOutgoingPacketType.InventoryEmpty);
            message.AddByte((byte)slot);
        }
        else
        {
            message.AddByte((byte)GameOutgoingPacketType.InventoryItem);
            message.AddByte((byte)slot);
            message.AddItem(inventory[slot], ShowItemDescription);
        }
    }
}