using Domain.Chat;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Helpers;
using Domain.Common.Location;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Tasks;
using System.Collections.Generic;

namespace PoriginsServer.Server.Events.Creature;

public class CreatureStartedWalkingEventHandler(IGameServer game)
{
    private readonly IDictionary<uint, uint> _eventWalks = new Dictionary<uint, uint>();

    public void Execute(IWalkableCreature creature)
    {
        _eventWalks.TryGetValue(creature.CreatureId, out var eventWalk);

        if (eventWalk != 0) return;

        //todo: 1098 resting new speed calculation
        //var nextStep = creature.GetNextStep();
        //var nextLocation = creature.Location.GetNextLocation(nextStep);

        //var eventId = game.Scheduler.AddEvent(new SchedulerEvent(creature.GetStepDelay(creature.Location, nextLocation), () => Move(creature)));

        var eventId = game.Scheduler.AddEvent(new SchedulerEvent(creature.GetStepDelay(), () => Move(creature)));

        _eventWalks.AddOrUpdate(creature.CreatureId, eventId);
    }

    private void Move(IWalkableCreature creature)
    {
        _eventWalks.TryGetValue(creature.CreatureId, out var eventWalk);

        if (creature.HasNextStep)
        {
            var nextStep = creature.GetNextStep();
            if (nextStep.IsDrunk()) creature.Say("Hicks!", SpeechType.MonsterSay);

            game.Map.MoveCreature(creature, nextStep.GetOriginalDirection());
        }

        else
        {
            if (eventWalk != 0)
            {
                game.Scheduler.CancelEvent(eventWalk);

                eventWalk = 0;
                _eventWalks.Remove(creature.CreatureId);
            }
        }

        if (eventWalk == 0) return;

        _eventWalks.Remove(creature.CreatureId);
        Execute(creature);
    }
}