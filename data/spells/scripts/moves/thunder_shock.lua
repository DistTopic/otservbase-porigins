local damage = {-35, -50}

function onGetFormulaValues(player, level, magicLevel)
    local min = (level * 2 + magicLevel * 3) * damageMultiplierMoves.singletarget + damage[1]
    local max = (level * 2 + magicLevel * 3) * damageMultiplierMoves.singletarget + damage[2]
    return -min, -max
end

local combat = createCombatObject()
setCombatParam(combat, COMBAT_PARAM_TYPE, COMBAT_ENERGYDAMAGE)
setCombatParam(combat, COMBAT_PARAM_EFFECT, CONST_ME_ENERGYHIT)
setCombatParam(combat, COMBAT_PARAM_DISTANCEEFFECT, CONST_ANI_ENERGY)
setCombatCallback(combat, CALLBACK_PARAM_SKILLVALUE, "onGetFormulaValues")

function onCastSpell(creature, variant)
    return doCombat(creature, combat, variant)
end
