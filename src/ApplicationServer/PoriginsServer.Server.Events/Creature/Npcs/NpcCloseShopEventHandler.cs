using Domain.Common.Contracts.Creatures;
using PoriginsServer.Networking.Packets.Outgoing.Npc;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Events.Creature.Npcs;

public class NpcCloseShopEventHandler(IGameServer game)
{
    public void Execute(ISociableCreature to)
    {
        if (!game.CreatureManager.GetPlayerConnection(to.CreatureId, out var connection)) return;
        connection.OutgoingPackets.Enqueue(new CloseShopPacket());
        connection.Send();
    }
}