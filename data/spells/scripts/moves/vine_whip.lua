local damage = {-30, -45}

function onGetFormulaValues(player, level, magicLevel)
    local min = (level * 2 + magicLevel * 2.5) * damageMultiplierMoves.singletarget + damage[1]
    local max = (level * 2 + magicLevel * 2.5) * damageMultiplierMoves.singletarget + damage[2]
    return -min, -max
end

local combat = createCombatObject()
setCombatParam(combat, COMBAT_PARAM_TYPE, COMBAT_EARTHDAMAGE)
setCombatParam(combat, COMBAT_PARAM_EFFECT, CONST_ME_GREEN_RINGS)
setCombatParam(combat, COMBAT_PARAM_DISTANCEEFFECT, CONST_ANI_EARTH)
setCombatCallback(combat, CALLBACK_PARAM_SKILLVALUE, "onGetFormulaValues")

function onCastSpell(creature, variant)
    return doCombat(creature, combat, variant)
end
