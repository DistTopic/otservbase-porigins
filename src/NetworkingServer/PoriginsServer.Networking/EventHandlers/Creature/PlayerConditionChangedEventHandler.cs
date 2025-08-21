using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Parsers;
using Domain.Creatures.Models.Bases.Events;
using PoriginsServer.Networking.Packets.Outgoing.Player;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Networking.EventHandlers.Creature;

public class PlayerConditionChangedEventHandler(IGameServer game)
    : INetworkingEventHandler<CreatureConditionAddedEvent>, INetworkingEventHandler<CreatureConditionRemovedEvent>
{
    public void Handle(CreatureConditionAddedEvent @event)
    {
        SendPackets(@event.Creature);
    }

    public void Handle(CreatureConditionRemovedEvent @event)
    {
        SendPackets(@event.Creature);
    }

    private void SendPackets(ICreature creature)
    {
        if (creature is not IPlayer player) return;
        if (!game.CreatureManager.GetPlayerConnection(creature.CreatureId, out var connection)) return;

        ushort icons = 0;

        foreach (var condition in player.Conditions) icons |= (ushort)ConditionIconParser.Parse(condition.Key);

        connection.OutgoingPackets.Enqueue(new ConditionIconPacket(icons));
        connection.Send();
    }
}