using System;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Results;
using Domain.Creatures.Player;
using Domain.Spells;
using Domain.Spells.Entities;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Helpers;

namespace PoriginsServer.Extensions.Spells.Commands;

public class AttrPlayerCommand : CommandSpell
{
    private static void AdjustExperience(IPlayer player, int level)
    {
        if (level < 0)
        {
            var expTarget = Skill.CalculateExpByLevel(player.Level - Math.Abs(level));
            player.LoseExperience((long)expTarget);
            return;
        }

        var expForNewLevel = Skill.CalculateExpByLevel(player.Level + level);
        player.GainExperience((long)(expForNewLevel - player.Experience));
    }

    public override Result OnCast(ICombatActor caster, IThing target, bool isHotkey)
    {
        if (Params.Length != 2)
            return Result.NotApplicable;

        var ctx = IoC.GetInstance<IGameCreatureManager>();
        ctx.TryGetPlayer(Params[0].ToString(), out var player);

        if (player is null)
            return Result.NotApplicable;

        if (!int.TryParse((string)Params[1], out var level))
            return Result.NotApplicable;

        AdjustExperience(player, level);

        return Result.Success;
    }
}