---@diagnostic disable: lowercase-global

local combat = Combat()
combat:setParameter(COMBAT_PARAM_TYPE, COMBAT_ICEDAMAGE)
combat:setParameter(COMBAT_PARAM_EFFECT, CONST_ME_ICEATTACK)
combat:setParameter(COMBAT_PARAM_DISTANCEEFFECT, CONST_ANI_SMALLICE)

combat:setCallback(CALLBACK_PARAM_LEVELMAGICVALUE, function(player, level, maglevel)
    local min = (level / 5) + (maglevel * 2.8) + 16
    local max = (level / 5) + (maglevel * 4.4) + 28
    return -min, -max
end)

local spell = Spell("instant")

spell:onCastSpell(function(creature, var)
    return combat:execute(creature, var)
end)

spell:group("attack", "special")
spell:id(152)
spell:name("Strong Ice Strike")
spell:words("exori gran frigo")
spell:level(80)
spell:mana(60)
spell:isPremium(true)
spell:range(3)
spell:needCasterTargetOrDirection(true)
spell:blockWalls(true)
spell:cooldown(8 * 1000)
spell:groupCooldown(2 * 1000, 8 * 1000)
spell:needLearn(false)
spell:vocation("druid;true", "elder druid;true")
spell:register()
