using System;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Results;
using Domain.Spells;
using Domain.Spells.Entities;
using Domain.World;
using PoriginsServer.Server.Helpers;

namespace PoriginsServer.Extensions.Spells.Commands;

public class WorldLightCommand : CommandSpell
{
    public override Result OnCast(ICombatActor caster, IThing target, bool isHotkey)
    {
        var input = Params?.Length > 0 ? Params[0].ToString() : string.Empty;
        var world = IoC.GetInstance<World>();

        if (world is null)
            return Result.NotApplicable;

        if (!Enum.TryParse(input, true, out Period period))
            return Result.NotApplicable;

        world.WorldLight.SetWorldLight(period);

        return Result.Success;
    }
}