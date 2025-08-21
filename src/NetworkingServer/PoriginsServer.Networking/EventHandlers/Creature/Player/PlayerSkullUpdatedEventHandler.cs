using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.World;
using PoriginsServer.Networking.Packets.Outgoing.Player;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Networking.EventHandlers.Creature.Player;

public class PlayerSkullUpdatedEventHandler(IMap map, IGameCreatureManager creatureManager)
    : INetworkEventHandler<ICreature>
{
    public void Subscribe(ICreature entity)
    {
        if (entity is not IPlayer player) return;
        player.PlayerSkull.OnSkullUpdated += Execute;
    }

    public void Unsubscribe(ICreature entity)
    {
        if (entity is not IPlayer player) return;
        player.PlayerSkull.OnSkullUpdated -= Execute;
    }

    public void Execute(IPlayer player)
    {
        foreach (var spectator in map.GetPlayersAtPositionZone(player.Location))
        {
            if (spectator is not IPlayer spectatorPlayer) continue;

            if (!creatureManager.GetPlayerConnection(spectator.CreatureId, out var connection)) continue;

            connection.Send(new PlayerSkullPacket
            {
                Player = player,
                Spectator = spectatorPlayer
            });
        }
    }
}