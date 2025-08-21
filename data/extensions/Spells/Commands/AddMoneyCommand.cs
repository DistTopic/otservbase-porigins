using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Results;
using Domain.Spells;
using Domain.Spells.Entities;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Helpers;

namespace PoriginsServer.Extensions.Spells.Commands;

public class AddMoneyCommand : CommandSpell
{
    public override Result OnCast(ICombatActor caster, IThing target, bool isHotkey)
    {
        if (Params.Length != 2)
            return Result.NotPossible;

        var ctx = IoC.GetInstance<IGameCreatureManager>();
        ctx.TryGetPlayer(Params[0].ToString(), out var targetPlayer);

        if (targetPlayer is null)
            return Result.NotPossible;

        ulong.TryParse(Params[1].ToString(), out var amount);

        targetPlayer.Bank?.Credit(amount);

        return Result.Success;
    }
}