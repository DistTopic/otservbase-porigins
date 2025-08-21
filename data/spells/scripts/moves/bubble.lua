local damage = {-25, -40}

function onGetFormulaValues(player, level, magicLevel)
    local min = (level * 2 + magicLevel * 2) * damageMultiplierMoves.singletarget + damage[1]
    local max = (level * 2 + magicLevel * 2) * damageMultiplierMoves.singletarget + damage[2]
    return -min, -max
end

local combat = createCombatObject()
setCombatParam(combat, COMBAT_PARAM_TYPE, COMBAT_WATERDAMAGE)
setCombatParam(combat, COMBAT_PARAM_EFFECT, CONST_ME_WATERSPLASH)
setCombatParam(combat, COMBAT_PARAM_DISTANCEEFFECT, CONST_ANI_WATERSPLASH)
setCombatCallback(combat, CALLBACK_PARAM_SKILLVALUE, "onGetFormulaValues")

function onCastSpell(creature, variant)
    return doCombat(creature, combat, variant)
end
