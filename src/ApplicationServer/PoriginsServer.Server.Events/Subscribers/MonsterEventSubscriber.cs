using Domain.Common.Contracts.Creatures;
using PoriginsServer.Server.Events.Combat;
using PoriginsServer.Server.Events.Creature;

namespace PoriginsServer.Server.Events.Subscribers;

public class MonsterEventSubscriber(
    CreatureWasBornEventHandler creatureWasBornEventHandler,
    CreatureAttackEventHandler creatureAttackEventHandler
) : ICreatureEventSubscriber
{
    public void Subscribe(ICreature creature)
    {
        if (creature is not IMonster monster) return;

        monster.OnWasBorn += creatureWasBornEventHandler.Execute;
        monster.OnAttackEnemy += creatureAttackEventHandler.Execute;
    }

    public void Unsubscribe(ICreature creature)
    {
        if (creature is not IMonster monster) return;

        monster.OnWasBorn -= creatureWasBornEventHandler.Execute;
        monster.OnAttackEnemy -= creatureAttackEventHandler.Execute;
    }
}