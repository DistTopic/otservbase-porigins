using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using PoriginsServer.Networking.Packets.Outgoing.Login;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Tasks;

namespace PoriginsServer.Networking.EventHandlers.Creature;

public class CreatureKilledEventHandler(IGameServer game) : INetworkEventHandler<ICreature>
{
    public void Subscribe(ICreature entity)
    {
        if (entity is not ICombatActor combatActor) return;
        combatActor.OnDeath += Execute;
    }

    public void Unsubscribe(ICreature creature)
    {
        if (creature is not ICombatActor combatActor) return;
        combatActor.OnDeath -= Execute;
    }

    private void Execute(ICombatActor creature, IThing by)
    {
        game.Scheduler.AddEvent(new SchedulerEvent(200, () =>
        {
            //send packets to killed player
            if (creature is not IPlayer ||
                !game.CreatureManager.GetPlayerConnection(creature.CreatureId, out var connection)) return;

            connection.OutgoingPackets.Enqueue(new ReLoginWindowOutgoingPacket());
            connection.Send();
        }));
    }
}