using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.World;
using Domain.Creatures.Events;
using PoriginsServer.Networking.Packets.Outgoing.Creature;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Networking.EventHandlers.Creature;

public class CreatureChangedLightEventHandler(IMap map, IGameCreatureManager creatureManager)
    : INetworkingEventHandler<CreatureChangedLightEvent>
{
    public void Handle(CreatureChangedLightEvent @event)
    {
        var creature = @event.Creature;

        foreach (var spectator in map.GetPlayersAtPositionZone(creature.Location))
        {
            if (!creature.CanSee(spectator.Location)) continue;

            if (!creatureManager.GetPlayerConnection(spectator.CreatureId, out var connection)) continue;
            connection.OutgoingPackets.Enqueue(new CreatureLightPacket(creature as IPlayer));
            connection.Send();
        }
    }
}