using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Results;
using Domain.Spells;
using Domain.Spells.Entities;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Helpers;

namespace PoriginsServer.Extensions.Spells.Commands;

public class GoToCommand : CommandSpell
{
    public override Result OnCast(ICombatActor caster, IThing target, bool isHotkey)
    {
        if (Params?.Length == 0) return Result.NotApplicable;

        var actorPlayer = (IPlayer)caster;

        // just only GOD can teleport to other players
        if (Params.Length == 1)
        {
            var creatureManager = IoC.GetInstance<IGameCreatureManager>();
            creatureManager.TryGetPlayer(Params[0].ToString(), out var targetPlayer);

            if (targetPlayer is null || targetPlayer.CreatureId == actorPlayer.CreatureId)
                return Result.NotApplicable;

            actorPlayer.TeleportTo(targetPlayer.Location);
            return Result.Success;
        }

        if (Params?.Length != 3) return Result.NotApplicable;

        ushort.TryParse(Params[0].ToString(), out var x);
        ushort.TryParse(Params[1].ToString(), out var y);
        byte.TryParse(Params[2].ToString(), out var z);

        caster.TeleportTo(x, y, z);

        return Result.Success;
    }
}