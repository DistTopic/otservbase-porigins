using Domain.Common;
using Domain.World;
using PoriginsServer.Networking.Packets.Outgoing.Map;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Networking.EventHandlers.World;

public class WorldLightChangedEventHandler(IGameCreatureManager creatureManager)
    : INetworkingEventHandler<WorldLightChangedEvent>
{
    public void Handle(WorldLightChangedEvent @event)
    {
        var players = creatureManager.GetAllLoggedPlayers();

        foreach (var player in players)
        {
            if (!creatureManager.GetPlayerConnection(player.CreatureId, out var connection)) return;

            connection.Send(new WorldLightPacket(@event.Level));
        }
    }
}