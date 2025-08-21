local damage = {-30, -50}
local area = createCombatArea(AREA_SQUAREWAVE3)

function onGetFormulaValues(player, level, magicLevel)
    local min = (level * 2 + magicLevel * 3) * damageMultiplierMoves.frontarea + damage[1]
    local max = (level * 2 + magicLevel * 3) * damageMultiplierMoves.frontarea + damage[2]
    return -min, -max
end

local combat = createCombatObject()
setCombatParam(combat, COMBAT_PARAM_TYPE, COMBAT_FIREDAMAGE)
setCombatParam(combat, COMBAT_PARAM_EFFECT, CONST_ME_EXPLOSIONHIT)
setCombatParam(combat, COMBAT_PARAM_DISTANCEEFFECT, CONST_ANI_FIRE)
setCombatArea(combat, area)
setCombatCallback(combat, CALLBACK_PARAM_SKILLVALUE, "onGetFormulaValues")

function onCastSpell(creature, variant)
    return doCombat(creature, combat, variant)
end
