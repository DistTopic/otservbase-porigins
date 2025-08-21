local combat = Combat()
combat:setParameter(COMBAT_PARAM_TYPE, COMBAT_DEATHDAMAGE)
combat:setParameter(COMBAT_PARAM_EFFECT, CONST_ME_MORTAREA)
combat:setParameter(COMBAT_PARAM_DISTANCEEFFECT, CONST_ANI_SUDDENDEATH)

combat:setCallback(CALLBACK_PARAM_LEVELMAGICVALUE, function(player, level, maglevel)
    local min = (level / 5) + (maglevel * 4.605) + 28
    local max = (level / 5) + (maglevel * 7.395) + 46
    return -min, -max
end)

local rune = Spell("rune")

rune:onCastSpell(function(creature, var, isHotkey)
    return combat:execute(creature, var)
end)

rune:id(8)
rune:group("attack")
rune:name("sudden death rune")
rune:runeId(2268)
rune:allowFarUse(true)
rune:checkFloor(true)
rune:blockWalls(true)
rune:charges(3)
rune:level(45)
rune:magicLevel(15)
rune:cooldown(2 * 1000)
rune:groupCooldown(2 * 1000)
rune:needTarget(true)
rune:isBlocking(true) -- True = Solid / False = Creature
rune:register()
