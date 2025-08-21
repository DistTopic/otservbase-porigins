using PoriginsServer.Data.InMemory.DataStores;
using Domain.Common;
using Domain.Common.Helpers;
using Domain.Creatures.Events.Player;
using PoriginsServer.Networking.Packets.Outgoing.Window;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Events.Player;

public class PlayerReadTextEventHandler(IGameServer game)
    : IApplicationEventHandler<PlayerReadTextEvent>
{
    public void Handle(PlayerReadTextEvent @event)
    {
        if (Guard.AnyNull(@event.Player, @event.Readable)) return;

        if (!game.CreatureManager.GetPlayerConnection(@event.Player.CreatureId, out var connection)) return;

        var id = ItemTextWindowStore.Add(@event.Player, @event.Readable);

        connection.OutgoingPackets.Enqueue(new TextWindowPacket(id, @event.Readable));

        connection.Send();
    }
}