local damage = {-10, -20}

function onGetFormulaValues(player, level, magicLevel)
    local min = (level * 1.5 + magicLevel * 1) * damageMultiplierMoves.singletarget + damage[1]
    local max = (level * 1.5 + magicLevel * 1) * damageMultiplierMoves.singletarget + damage[2]
    return -min, -max
end

local combat = createCombatObject()
setCombatParam(combat, COMBAT_PARAM_TYPE, COMBAT_PHYSICALDAMAGE)
setCombatParam(combat, COMBAT_PARAM_EFFECT, CONST_ME_HITAREA)
setCombatCallback(combat, CALLBACK_PARAM_SKILLVALUE, "onGetFormulaValues")

function onCastSpell(creature, variant)
    return doCombat(creature, combat, variant)
end
