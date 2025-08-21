-- Pokemon Move System
-- Handles Pokemon moves/spells execution

-- Function to execute Pokemon move
function doPokemonMove(caster, moveName, target, area)
    if not caster or not moveName then
        return false
    end
    
    -- Check if caster is a Pokemon
    if not caster:isMonster() then
        return false
    end
    
    -- Get move information from Pokemon data
    local moveData = getMoveDamageData(moveName)
    if not moveData then
        print("[ERROR] Move data not found for: " .. moveName)
        return false
    end
    
    -- Calculate base damage
    local baseDamage = moveData.damageMultiplier * caster:getTotalMagicAttack()
    
    -- Apply Pokemon combat bonuses
    local finalDamage = calculatePokemonDamage(caster, baseDamage, moveData.type, target)
    
    -- Execute the move
    if target and target:isCreature() then
        -- Single target move
        target:getPosition():sendMagicEffect(moveData.effect or CONST_ME_EXPLOSIONHIT)
        doTargetCombatHealth(caster, target, moveData.combatType, finalDamage, finalDamage, moveData.effect)
        
        -- Show move message
        local master = caster:getMaster()
        if master and master:isPlayer() then
            master:sendTextMessage(MESSAGE_STATUS_CONSOLE_BLUE, 
                string.format("%s used %s!", caster:getName(), moveName))
        end
    elseif area then
        -- Area move
        local position = caster:getPosition()
        doAreaCombatHealth(caster, moveData.combatType, position, area, finalDamage, finalDamage, moveData.effect)
        
        -- Show move message
        local master = caster:getMaster()
        if master and master:isPlayer() then
            master:sendTextMessage(MESSAGE_STATUS_CONSOLE_BLUE, 
                string.format("%s used %s!", caster:getName(), moveName))
        end
    end
    
    return true
end

-- Function to get move damage data
function getMoveDamageData(moveName)
    -- Basic move database - should be expanded
    local moveDatabase = {
        -- Normal moves
        ["tackle"] = {
            damageMultiplier = damageMultiplierMoves.singletarget,
            type = "normal",
            combatType = COMBAT_PHYSICALDAMAGE,
            effect = CONST_ME_HITAREA
        },
        ["scratch"] = {
            damageMultiplier = damageMultiplierMoves.singletarget,
            type = "normal", 
            combatType = COMBAT_PHYSICALDAMAGE,
            effect = CONST_ME_HITAREA
        },
        ["quick attack"] = {
            damageMultiplier = damageMultiplierMoves.singletarget,
            type = "normal",
            combatType = COMBAT_PHYSICALDAMAGE,
            effect = CONST_ME_HITAREA
        },
        
        -- Fire moves
        ["ember"] = {
            damageMultiplier = damageMultiplierMoves.singletarget,
            type = "fire",
            combatType = COMBAT_FIREDAMAGE,
            effect = CONST_ME_HITBYFIRE
        },
        ["fireball"] = {
            damageMultiplier = damageMultiplierMoves.areatarget,
            type = "fire",
            combatType = COMBAT_FIREDAMAGE,
            effect = CONST_ME_HITBYFIRE
        },
        ["flamethrower"] = {
            damageMultiplier = damageMultiplierMoves.frontlinear,
            type = "fire",
            combatType = COMBAT_FIREDAMAGE,
            effect = CONST_ME_HITBYFIRE
        },
        
        -- Water moves
        ["bubble"] = {
            damageMultiplier = damageMultiplierMoves.singletarget,
            type = "water",
            combatType = COMBAT_ICEDAMAGE,
            effect = CONST_ME_ICEATTACK
        },
        ["water gun"] = {
            damageMultiplier = damageMultiplierMoves.singletarget,
            type = "water",
            combatType = COMBAT_ICEDAMAGE,
            effect = CONST_ME_ICEATTACK
        },
        ["surf"] = {
            damageMultiplier = damageMultiplierMoves.frontarea,
            type = "water",
            combatType = COMBAT_ICEDAMAGE,
            effect = CONST_ME_ICEATTACK
        },
        
        -- Grass moves
        ["razor leaf"] = {
            damageMultiplier = damageMultiplierMoves.singletarget,
            type = "grass",
            combatType = COMBAT_EARTHDAMAGE,
            effect = CONST_ME_SMALLPLANTS
        },
        ["vine whip"] = {
            damageMultiplier = damageMultiplierMoves.frontlinear,
            type = "grass",
            combatType = COMBAT_EARTHDAMAGE,
            effect = CONST_ME_SMALLPLANTS
        },
        ["leaf storm"] = {
            damageMultiplier = damageMultiplierMoves.areawaves,
            type = "grass",
            combatType = COMBAT_EARTHDAMAGE,
            effect = CONST_ME_SMALLPLANTS
        },
        
        -- Electric moves
        ["thunder shock"] = {
            damageMultiplier = damageMultiplierMoves.singletarget,
            type = "electric",
            combatType = COMBAT_ENERGYDAMAGE,
            effect = CONST_ME_ENERGYHIT
        },
        ["thunder bolt"] = {
            damageMultiplier = damageMultiplierMoves.singletarget,
            type = "electric",
            combatType = COMBAT_ENERGYDAMAGE,
            effect = CONST_ME_ENERGYHIT
        },
        ["thunder"] = {
            damageMultiplier = damageMultiplierMoves.areatarget,
            type = "electric",
            combatType = COMBAT_ENERGYDAMAGE,
            effect = CONST_ME_ENERGYHIT
        }
    }
    
    return moveDatabase[moveName:lower()]
end

-- Override monster spell casting to use Pokemon move system
local originalMonsterSpell = Monster.castSpell
function Monster:castSpell(spell)
    if not self or not spell then
        return originalMonsterSpell(self, spell)
    end
    
    -- Check if this is a Pokemon move
    local spellName = spell:getName()
    if spellName and spellName:match("^##m%d+$") then
        -- This is a Pokemon move, handle it specially
        local target = self:getTarget()
        return doPokemonMove(self, spellName, target)
    end
    
    -- For regular spells, use original function
    return originalMonsterSpell(self, spell)
end

print("[POKEMON MOVES] Pokemon move system loaded successfully!")
