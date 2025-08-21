using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Services;
using Domain.Creatures.Models.Bases.Events;

namespace PoriginsServer.Server.Events.Creature;

public class CreatureKillEventHandler(IPlayerSkullService playerSkullService)
    : IApplicationEventHandler<CreatureKillEvent>
{
    public void Handle(CreatureKillEvent @event)
    {
        if (@event.Unjustified && @event.Killer is IPlayer aggressor && @event.Victim is IPlayer)
            playerSkullService.UpdatePlayerSkull(aggressor);
    }
}