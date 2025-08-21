using PoriginsServer.Data.Interfaces;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Results;
using Domain.Spells;
using Domain.Spells.Entities;
using PoriginsServer.Server.Commands.Player;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Helpers;

namespace PoriginsServer.Extensions.Spells.Commands;

public class BanPlayerCommand : CommandSpell
{
    private const string BANISH_REASON = "You have been banished by a gamemaster.";

    public override Result OnCast(ICombatActor caster, IThing target, bool isHotkey)
    {
        if (Params.Length == 0)
            return Result.NotApplicable;

        var ctx = IoC.GetInstance<IGameCreatureManager>();
        var playerLogOutCommand = IoC.GetInstance<PlayerLogOutCommand>();
        var accountRepository = IoC.GetInstance<IAccountRepository>();

        if (!ctx.TryGetPlayer(Params[0].ToString(), out var player))
            return Result.NotApplicable;

        if (player is null || player.CreatureId == caster.CreatureId)
            return Result.NotApplicable;

        var reason = Params[1]?.ToString() ?? BANISH_REASON;

        accountRepository.Ban(player.AccountId, reason, ((IPlayer)caster).AccountId).Wait();
        playerLogOutCommand.Execute(player, true);

        return Result.Success;
    }
}