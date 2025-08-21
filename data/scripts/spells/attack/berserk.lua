---@diagnostic disable: lowercase-global

local combat = Combat()
combat:setParameter(COMBAT_PARAM_TYPE, COMBAT_PHYSICALDAMAGE)
combat:setParameter(COMBAT_PARAM_EFFECT, CONST_ME_HITAREA)
combat:setParameter(COMBAT_PARAM_BLOCKARMOR, 1)
combat:setParameter(COMBAT_PARAM_USECHARGES, 1)
combat:setArea(createCombatArea(AREA_SQUARE1X1))

combat:setCallback(CALLBACK_PARAM_SKILLVALUE, function(player, skill, attack, factor)
    local level = player:getLevel()

    local min = (level / 5) + (skill + attack) * 0.5
    local max = (level / 5) + (skill + attack) * 1.5

    return -min * 1.1, -max * 1.1 -- TODO : Use New Real Formula instead of an %
end)

local spell = Spell("instant")

spell:onCastSpell(function(creature, var)
    return combat:execute(creature, var)
end)

spell:group("attack")
spell:id(80)
spell:name("Berserk")
spell:words("exori")
--spell:castSound(SOUND_EFFECT_TYPE_SPELL_BERSERK)
spell:level(35)
spell:mana(115)
spell:isPremium(true)
spell:needWeapon(true)
spell:cooldown(4 * 1000)
spell:groupCooldown(2 * 1000)
spell:needLearn(false)
spell:vocation("knight;true", "elite knight;true")
spell:register()
