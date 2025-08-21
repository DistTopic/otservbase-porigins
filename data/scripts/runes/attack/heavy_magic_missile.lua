local combat = Combat()
combat:setParameter(COMBAT_PARAM_TYPE, COMBAT_ENERGYDAMAGE)
combat:setParameter(COMBAT_PARAM_EFFECT, CONST_ME_ENERGYAREA)
combat:setParameter(COMBAT_PARAM_DISTANCEEFFECT, CONST_ANI_ENERGY)

combat:setCallback(CALLBACK_PARAM_LEVELMAGICVALUE, function(player, level, maglevel)
    local min = (level / 5) + (maglevel * 0.81) + 5
    local max = (level / 5) + (maglevel * 1.6) + 10
    return -min, -max
end)

local rune = Spell("rune")

rune:onCastSpell(function(creature, var, isHotkey)
    return combat:execute(creature, var)
end)

rune:id(8)
rune:group("attack")
rune:name("heavy magic missile rune")
rune:runeId(2311)
rune:allowFarUse(true)
rune:charges(10)
rune:level(25)
rune:magicLevel(3)
rune:cooldown(2 * 1000)
rune:groupCooldown(2 * 1000)
rune:needTarget(true)
rune:isBlocking(true) -- True = Solid / False = Creature
rune:register()
