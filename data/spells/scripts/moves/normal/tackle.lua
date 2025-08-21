local damageMultiplier = damageMultiplierMoves.singletarget
local areaEffect = 118
local area = createCombatArea(AREA_BEAM1)
local combat = COMBAT_PHYSICALDAMAGE

function onCastSpell(creature, variant)
	local target = creature:getTarget()
	if not target then return true end

	local damage = damageMultiplier * creature:getTotalMeleeAttack()
	local targetPosition = target:getPosition()

	doAreaCombatHealth(creature.uid, combat, targetPosition, area, -damage, -damage, areaEffect)

	return true
end
