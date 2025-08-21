local damage = {-60, -100}
local area = createCombatArea(AREA_CIRCLE3X3)

function onGetFormulaValues(player, level, magicLevel)
    local min = (level * 3 + magicLevel * 4) * damageMultiplierMoves.areatarget + damage[1]
    local max = (level * 3 + magicLevel * 4) * damageMultiplierMoves.areatarget + damage[2]
    return -min, -max
end

local combat = createCombatObject()
setCombatParam(combat, COMBAT_PARAM_TYPE, COMBAT_MAGICDAMAGE)
setCombatParam(combat, COMBAT_PARAM_EFFECT, CONST_ME_TELEPORT)
setCombatParam(combat, COMBAT_PARAM_DISTANCEEFFECT, CONST_ANI_ENERGY)
setCombatArea(combat, area)
setCombatCallback(combat, CALLBACK_PARAM_SKILLVALUE, "onGetFormulaValues")

function onCastSpell(creature, variant)
    return doCombat(creature, combat, variant)
end
