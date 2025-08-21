using System.Collections.Generic;
using System.Linq;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.World;
using Domain.Common.Creatures;
using Domain.Common.Location.Structs;
using PoriginsServer.Networking.Packets.Outgoing.Effect;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Helpers;

namespace PoriginsServer.Server.Services;

public static class EffectService
{
    public static void Send(Location location, EffectT effect, IEnumerable<ICreature> spectators = null)
    {
        var map = IoC.GetInstance<IMap>();
        var game = IoC.GetInstance<IGameServer>();

        if (spectators == null || !spectators.Any())
            spectators = map.GetPlayersAtPositionZone(location);

        foreach (var spectator in spectators)
        {
            if (!game.CreatureManager.GetPlayerConnection(spectator.CreatureId, out var connection)) continue;

            connection.OutgoingPackets.Enqueue(new MagicEffectPacket(location, effect));
            connection.Send();
        }
    }
}