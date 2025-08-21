using Domain.Common;
using Domain.Common.Creatures;
using Domain.Spells.Events;
using PoriginsServer.Networking.Packets.Outgoing;
using PoriginsServer.Networking.Packets.Outgoing.Effect;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Networking.EventHandlers.Creature;

public class PlayerCannotUseSpellEventHandler(IGameServer game) : INetworkingEventHandler<SpellFailedToCastEvent>
{
    public void Handle(SpellFailedToCastEvent @event)
    {
        foreach (var spectator in game.Map.GetPlayersAtPositionZone(@event.Caster.Location))
        {
            if (!game.CreatureManager.GetPlayerConnection(spectator.CreatureId, out var connection)) continue;

            connection.OutgoingPackets.Enqueue(new MagicEffectPacket(@event.Caster.Location, EffectT.Puff));
            connection.OutgoingPackets.Enqueue(new TextMessagePacket(TextMessageOutgoingParser.Parse(@event.Error),
                TextMessageOutgoingType.MESSAGE_STATUS_DEFAULT));
            connection.Send();
        }
    }
}