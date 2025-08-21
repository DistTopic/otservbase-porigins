using Domain.Combat.Attacks;
using Domain.Common.Combat.Structs;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.World;
using PoriginsServer.Scripts.LuaJIT.Enums;
using PoriginsServer.Scripts.LuaJIT.Models.Combat;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Scripts.LuaJIT.Services;

public class LuaCombatService(
    NonAggressiveCombatService nonAggressiveCombatService,
    IGameCreatureManager gameCreatureManager,
    IMap map,
    IAttackService attackService)
{
    public void Execute(LuaCombat combat, ICreature actor, LuaVariant variant)
    {
        IThing target = null;

        //if variant is a number, get the target creature
        if (variant.Type == LuaVariantType.VARIANT_NUMBER)
        {
            gameCreatureManager.TryGetCreature(variant.Number, out var targetCreature);
            target = targetCreature;
        }

        //if variant is a position, get the target tile
        if (variant.Type == LuaVariantType.VARIANT_POSITION) target = map.GetTile(variant.Pos);

        //if combat is not aggressive, execute non-aggressive combat
        if (combat.Parameters.TryGetValue(CombatParam.COMBAT_PARAM_AGGRESSIVE, out var aggressive) && aggressive == 0)
        {
            nonAggressiveCombatService.Execute(combat, actor, target);
            return;
        }

        //execute aggressive combat
        var combatParameter = combat.BuildCombatParameter(actor as IPlayer, target);
        attackService.Execute(new AttackInput(actor, target, combatParameter));
    }
}