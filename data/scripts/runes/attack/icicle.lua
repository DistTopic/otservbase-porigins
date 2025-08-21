local combat = Combat()
combat:setParameter(COMBAT_PARAM_TYPE, COMBAT_ICEDAMAGE)
combat:setParameter(COMBAT_PARAM_EFFECT, CONST_ME_ICEAREA)
combat:setParameter(COMBAT_PARAM_DISTANCEEFFECT, CONST_ANI_ICE)

combat:setCallback(CALLBACK_PARAM_LEVELMAGICVALUE, function(player, level, maglevel)
    local min = (level / 5) + (maglevel * 1.81) + 10
    local max = (level / 5) + (maglevel * 3) + 18
    return -min, -max
end)

local rune = Spell("rune")

rune:onCastSpell(function(creature, var, isHotkey)
    return combat:execute(creature, var)
end)

rune:id(114)
rune:group("attack")
rune:name("icicle rune")
rune:runeId(2271)
rune:allowFarUse(true)
rune:charges(5)
rune:level(28)
rune:magicLevel(4)
rune:cooldown(2 * 1000)
rune:groupCooldown(2 * 1000)
rune:needTarget(true) -- True = Solid / False = Creature
rune:register()
