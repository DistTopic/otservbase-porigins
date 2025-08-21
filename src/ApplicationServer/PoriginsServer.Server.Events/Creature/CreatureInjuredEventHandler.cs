using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Services;
using Domain.Creatures.Events;
using Domain.Items.Items;
using Domain.Services;

namespace PoriginsServer.Server.Events.Creature;

public class CreatureInjuredEventHandler(BloodPoolService bloodPoolService, IPlayerSkullService playerSkullService)
    : IApplicationEventHandler<CreatureInjuredEvent>
{
    public void Handle(CreatureInjuredEvent @event)
    {
        var target = @event.Victim;

        foreach (var combatDamage in @event.DamageList)
        {
            if (combatDamage is not { Damage: > 0, IsElementalDamage: false }) continue;

            bloodPoolService.CreateSplash(target as ICombatActor, combatDamage);
            return;
        }

        if (@event.Enemy is MagicField { Owner: IPlayer player } && !Equals(player, @event.Victim))
            playerSkullService.UpdatePlayerSkull(player);
    }
}