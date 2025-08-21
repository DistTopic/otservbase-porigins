using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.World;
using Domain.Common.Creatures;
using Domain.Common.Helpers;
using PoriginsServer.Networking.Packets.Outgoing.Creature;
using PoriginsServer.Networking.Packets.Outgoing.Effect;
using PoriginsServer.Networking.Packets.Outgoing.Item;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Server.Events.Creature;

public class CreatureAddedOnMapEventHandler : IEventHandler
{
    private readonly IGameServer game;

    public CreatureAddedOnMapEventHandler(IGameServer game)
    {
        this.game = game;
    }

    public void Execute(IWalkableCreature creature, ICylinder cylinder)
    {
        if (Guard.AnyNull(cylinder, cylinder.TileSpectators, creature)) return;

        var tile = cylinder.ToTile;
        if (tile.IsNull()) return;

        foreach (var cylinderSpectator in cylinder.TileSpectators)
        {
            var spectator = cylinderSpectator.Spectator;

            if (spectator is not IPlayer spectatorPlayer) continue;
            if (Equals(creature, spectator)) continue;

            if (!spectator.CanSee(creature.Location)) continue;

            if (!game.CreatureManager.GetPlayerConnection(spectator.CreatureId, out var connection)) continue;

            SendPacketsToSpectator(game, spectatorPlayer, creature, connection,
                cylinderSpectator.ToStackPosition == byte.MaxValue
                    ? cylinderSpectator.FromStackPosition
                    : cylinderSpectator.ToStackPosition);

            connection.Send();
        }
    }

    private static void SendPacketsToSpectator(IGameServer game, IPlayer playerToSend, IWalkableCreature creatureAdded,
        IConnection connection, byte stackPosition)
    {
        connection.OutgoingPackets.Enqueue(new AddAtStackPositionPacket(game.Map, creatureAdded, stackPosition, playerToSend));
        connection.OutgoingPackets.Enqueue(new AddCreaturePacket(playerToSend, creatureAdded));
        connection.OutgoingPackets.Enqueue(new MagicEffectPacket(creatureAdded.Location, EffectT.BubbleBlue));
    }
}