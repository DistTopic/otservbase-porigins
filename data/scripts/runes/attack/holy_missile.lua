local combat = Combat()
combat:setParameter(COMBAT_PARAM_TYPE, COMBAT_HOLYDAMAGE)
combat:setParameter(COMBAT_PARAM_EFFECT, CONST_ME_HOLYDAMAGE)
combat:setParameter(COMBAT_PARAM_DISTANCEEFFECT, CONST_ANI_HOLY)

combat:setCallback(CALLBACK_PARAM_LEVELMAGICVALUE, function(player, level, maglevel)
    local min = (level / 5) + (maglevel * 1.79) + 11
    local max = (level / 5) + (maglevel * 3.75) + 24
    return -min, -max
end)

local rune = Spell("rune")

rune:onCastSpell(function(creature, var, isHotkey)
    return combat:execute(creature, var)
end)

rune:id(130)
rune:group("attack")
rune:name("holy missile rune")
rune:runeId(2295)
rune:allowFarUse(true)
rune:charges(5)
rune:level(27)
rune:magicLevel(4)
rune:cooldown(2 * 1000)
rune:groupCooldown(2 * 1000)
rune:needTarget(true)
rune:isBlocking(true) -- True = Solid / False = Creature
rune:vocation("paladin;true", "royal paladin;true")
rune:register()
