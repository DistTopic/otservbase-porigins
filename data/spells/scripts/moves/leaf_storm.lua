local damage = {-70, -120}
local area = createCombatArea(AREA_SQUAREWAVE5)

function onGetFormulaValues(player, level, magicLevel)
    local min = (level * 4 + magicLevel * 5) * damageMultiplierMoves.areatarget + damage[1]
    local max = (level * 4 + magicLevel * 5) * damageMultiplierMoves.areatarget + damage[2]
    return -min, -max
end

local combat = createCombatObject()
setCombatParam(combat, COMBAT_PARAM_TYPE, COMBAT_EARTHDAMAGE)
setCombatParam(combat, COMBAT_PARAM_EFFECT, CONST_ME_GREEN_RINGS)
setCombatParam(combat, COMBAT_PARAM_DISTANCEEFFECT, CONST_ANI_EARTH)
setCombatArea(combat, area)
setCombatCallback(combat, CALLBACK_PARAM_SKILLVALUE, "onGetFormulaValues")

function onCastSpell(creature, variant)
    return doCombat(creature, combat, variant)
end
