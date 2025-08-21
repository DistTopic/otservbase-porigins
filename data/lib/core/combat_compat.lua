-- PokeDashPota Combat Compatibility Functions - EXACT COPY

-- Combat types from PokeDashPota
COMBAT_FIREDAMAGE = COMBAT_FIRE
COMBAT_ICEDAMAGE = COMBAT_ICE
COMBAT_ENERGYDAMAGE = COMBAT_ENERGY
COMBAT_EARTHDAMAGE = COMBAT_EARTH
COMBAT_PHYSICALDAMAGE = COMBAT_PHYSICAL
COMBAT_ELECTRICDAMAGE = COMBAT_ENERGY

-- Area definitions from PokeDashPota
AREA_BEAM1 = {
    {3}
}

AREA_BEAM5 = {
    {1},
    {1},
    {1},
    {1},
    {3}
}

AREA_BEAM7 = {
    {1},
    {1},
    {1},
    {1},
    {1},
    {1},
    {3}
}

AREA_CIRCLE1X1 = {
    {1, 1, 1},
    {1, 3, 1},
    {1, 1, 1}
}

AREA_CIRCLE2X2 = {
    {0, 1, 1, 1, 0},
    {1, 1, 1, 1, 1},
    {1, 1, 3, 1, 1},
    {1, 1, 1, 1, 1},
    {0, 1, 1, 1, 0}
}

AREA_CIRCLE3X3 = {
    {0, 0, 1, 1, 1, 0, 0},
    {0, 1, 1, 1, 1, 1, 0},
    {1, 1, 1, 1, 1, 1, 1},
    {1, 1, 1, 3, 1, 1, 1},
    {1, 1, 1, 1, 1, 1, 1},
    {0, 1, 1, 1, 1, 1, 0},
    {0, 0, 1, 1, 1, 0, 0}
}

AREA_SQUAREWAVE3 = {
    {1, 1, 1},
    {1, 3, 1},
    {1, 1, 1}
}

AREA_SQUAREWAVE5 = {
    {1, 1, 1, 1, 1},
    {1, 1, 1, 1, 1},
    {1, 1, 3, 1, 1},
    {1, 1, 1, 1, 1},
    {1, 1, 1, 1, 1}
}

AREA_SQUAREWAVE6 = {
    {1, 1, 1, 1, 1, 1},
    {1, 1, 1, 1, 1, 1},
    {1, 1, 1, 1, 1, 1},
    {1, 1, 1, 3, 1, 1},
    {1, 1, 1, 1, 1, 1},
    {1, 1, 1, 1, 1, 1},
    {1, 1, 1, 1, 1, 1}
}

AREA_FRONT1 = {
    {0, 1, 0},
    {0, 3, 0}
}

AREA_FRONT2 = {
    {0, 0, 1, 0, 0},
    {0, 1, 1, 1, 0},
    {0, 0, 3, 0, 0}
}

AREA_FRONT3 = {
    {0, 0, 0, 1, 0, 0, 0},
    {0, 0, 1, 1, 1, 0, 0},
    {0, 1, 1, 1, 1, 1, 0},
    {0, 0, 0, 3, 0, 0, 0}
}

-- PokeDashPota compatibility functions
function doSendDistanceShoot(fromPos, toPos, effect)
    if fromPos and toPos and effect then
        Position(fromPos):sendDistanceEffect(toPos, effect)
        return true
    end
    return false
end

function doSendMagicEffect(pos, effect)
    if pos and effect then
        Position(pos):sendMagicEffect(effect)
        return true
    end
    return false
end

function doAreaCombatHealth(cid, combatType, pos, area, min, max, effect, defenseType)
    local creature = Creature(cid)
    if not creature then
        return false
    end
    
    local combat = Combat()
    combat:setParameter(COMBAT_PARAM_TYPE, combatType)
    combat:setParameter(COMBAT_PARAM_EFFECT, effect or CONST_ME_NONE)
    
    if area then
        combat:setArea(createCombatArea(area))
    end
    
    -- Apply damage modifiers for Pokemon
    local damage = math.random(math.abs(min), math.abs(max))
    if min < 0 then 
        damage = -damage 
    end
    
    return combat:execute(creature, Variant(pos))
end

function doTargetCombatHealth(cid, target, combatType, min, max, effect, defenseType)
    local creature = Creature(cid)
    local targetCreature = Creature(target)
    
    if not creature or not targetCreature then
        return false
    end
    
    local combat = Combat()
    combat:setParameter(COMBAT_PARAM_TYPE, combatType)
    combat:setParameter(COMBAT_PARAM_EFFECT, effect or CONST_ME_NONE)
    
    local damage = math.random(math.abs(min), math.abs(max))
    if min < 0 then 
        damage = -damage 
    end
    
    return combat:execute(creature, Variant(targetCreature:getId()))
end

function createCombatArea(area)
    if type(area) == "table" then
        local combatArea = {}
        for i = 1, #area do
            combatArea[i] = {}
            for j = 1, #area[i] do
                combatArea[i][j] = area[i][j]
            end
        end
        return createCombatArea(combatArea)
    end
    return area
end

print("[POKEMON COMBAT] PokeDashPota combat compatibility loaded!")
