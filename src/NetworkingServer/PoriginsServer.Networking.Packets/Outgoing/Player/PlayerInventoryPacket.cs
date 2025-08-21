using Domain.Common.Contracts.Creatures;
using Domain.Creatures.Player.Inventory;
using PoriginsServer.Server.Common.Contracts.Network;
using System;

namespace PoriginsServer.Networking.Packets.Outgoing.Player;

public class PlayerInventoryPacket : OutgoingPacket
{
    private readonly IInventory inventory;

    public PlayerInventoryPacket(IInventory inventory)
    {
        this.inventory = inventory;
    }

    public required bool ShowItemDescription { get; init; }

    public override void WriteToMessage(INetworkMessage message)
    {
        void SendInventoryItem(Slot slot)
        {
            var item = inventory[slot];

            //todo: 1098 implements this
            if (item == null)
            {
                message.AddByte((byte)GameOutgoingPacketType.InventoryEmpty);
                message.AddByte((byte)slot);
            }
            else
            {
                message.AddByte((byte)GameOutgoingPacketType.InventoryItem);
                message.AddByte((byte)slot);
                message.AddItem(item, ShowItemDescription);
            }
        }

        SendInventoryItem(Slot.Head);
        SendInventoryItem(Slot.Necklace);
        SendInventoryItem(Slot.Backpack);
        SendInventoryItem(Slot.Body);
        SendInventoryItem(Slot.Right);
        SendInventoryItem(Slot.Left);
        SendInventoryItem(Slot.Legs);
        SendInventoryItem(Slot.Feet);
        SendInventoryItem(Slot.Ring);
        SendInventoryItem(Slot.Ammo);
        SendInventoryItem(Slot.Purse);
        SendInventoryItem(Slot.Info);
    }
}