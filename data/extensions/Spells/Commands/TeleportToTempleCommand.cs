using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Creatures;
using Domain.Common.Location.Structs;
using Domain.Common.Results;
using Domain.Spells;
using Domain.Spells.Entities;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Helpers;
using PoriginsServer.Server.Services;

namespace PoriginsServer.Extensions.Spells.Commands;

public class TeleportToTempleCommand : CommandSpell
{
    public override Result OnCast(ICombatActor caster, IThing target, bool isHotkey)
    {
        var playerName = Params?.Length > 0 ? Params[0].ToString() : caster.Name;
        var gameManager = IoC.GetInstance<IGameCreatureManager>();

        if (!gameManager.TryGetPlayer(playerName, out var player)) return Result.Fail(InvalidOperation.PlayerNotFound);

        var location = new Location(player.Town.Coordinate);
        player.TeleportTo(location);
        EffectService.Send(location, EffectT.BubbleBlue);
        return Result.Success;
    }
}