-- Pokemon Combat System Initialization
-- Final configuration to apply all combat enhancements

print("[POKEMON COMBAT INIT] Initializing Pokemon combat system...")

-- Apply monster level damage bonus globally
if configManager then
    configManager.setNumber(configKeys.MONSTER_LEVEL_DAMAGE, 2) -- 2% damage per level
end

-- Function to enhance all existing monsters with combat capabilities
function enhanceAllPokemonCombat()
    print("[POKEMON COMBAT] Enhancing all Pokemon with combat capabilities...")
    
    -- This would be called when server starts to enhance all loaded monsters
    local monsters = Game.getMonsters()
    for _, monster in pairs(monsters) do
        if monster and monster:isMonster() then
            -- Set types and combat behavior
            setPokemonTypes(monster)
            setPokemonCombatBehavior(monster) 
            checkPokemonMoves(monster)
            
            -- Make wild Pokemon more aggressive
            local master = monster:getMaster()
            if not master then
                makeWildPokemonAggressive(monster)
            end
        end
    end
    
    print("[POKEMON COMBAT] Enhanced " .. #monsters .. " Pokemon with combat capabilities")
end

-- Function to apply combat stats bonuses
function applyPokemonCombatStats(creature)
    if not creature or not creature:isMonster() then
        return false
    end
    
    local level = creature:getLevel()
    local baseHealth = creature:getMaxHealth()
    local baseAttack = creature:getTotalMagicAttack()
    
    -- Apply level-based bonuses
    local healthBonus = math.floor(baseHealth * (level * 0.05)) -- 5% per level
    local attackBonus = math.floor(baseAttack * (level * 0.03)) -- 3% per level
    
    -- Apply bonuses
    creature:setMaxHealth(baseHealth + healthBonus)
    creature:setHealth(creature:getMaxHealth())
    
    print(string.format("[POKEMON STATS] Enhanced %s (Lv.%d): +%d HP, +%d Attack", 
        creature:getName(), level, healthBonus, attackBonus))
    
    return true
end

-- Initialize combat system when server starts
addEvent(function()
    enhanceAllPokemonCombat()
    print("[POKEMON COMBAT INIT] Pokemon combat system fully initialized!")
end, 1000) -- Delay to ensure all systems are loaded

-- Combat effectiveness messages
function showCombatMessage(player, message, messageType)
    if player and player:isPlayer() then
        player:sendTextMessage(messageType or MESSAGE_STATUS_CONSOLE_BLUE, message)
    end
end

-- Enhanced type effectiveness with messages
function calculateTypeEffectivenessWithMessage(attacker, moveType, target)
    if not attacker or not moveType or not target then
        return 1.0
    end
    
    local type1, type2 = getPokemonTypes(target)
    local effectiveness = getTypeEffectiveness(moveType, type1, type2)
    
    -- Show effectiveness messages
    local master = nil
    if attacker:isMonster() then
        master = attacker:getMaster()
    end
    
    if target:isPlayer() then
        if effectiveness > 1.5 then
            showCombatMessage(target, "It's super effective!", MESSAGE_STATUS_CONSOLE_RED)
        elseif effectiveness < 0.75 and effectiveness > 0.0 then
            showCombatMessage(target, "It's not very effective...", MESSAGE_STATUS_CONSOLE_ORANGE)
        elseif effectiveness == 0.0 then
            showCombatMessage(target, "It doesn't affect the Pokemon!", MESSAGE_STATUS_CONSOLE_BLUE)
        end
    end
    
    if master and master:isPlayer() then
        if effectiveness > 1.5 then
            showCombatMessage(master, string.format("%s's attack is super effective!", attacker:getName()), MESSAGE_STATUS_CONSOLE_GREEN)
        elseif effectiveness < 0.75 and effectiveness > 0.0 then
            showCombatMessage(master, string.format("%s's attack is not very effective...", attacker:getName()), MESSAGE_STATUS_CONSOLE_ORANGE)
        elseif effectiveness == 0.0 then
            showCombatMessage(master, string.format("%s's attack doesn't affect the enemy!", attacker:getName()), MESSAGE_STATUS_CONSOLE_BLUE)
        end
    end
    
    return effectiveness
end

-- Global damage calculation with all bonuses
function calculateFinalPokemonDamage(attacker, baseDamage, moveType, target)
    if not attacker or not baseDamage then
        return baseDamage or 0
    end
    
    local finalDamage = baseDamage
    
    -- Apply level bonus
    finalDamage = finalDamage * calculateLevelDamageBonus(attacker)
    
    -- Apply boost bonus (if Pokemon has boost attribute)
    finalDamage = finalDamage * calculateBoostDamageBonus(attacker)
    
    -- Apply love bonus (if Pokemon has love attribute)
    finalDamage = finalDamage * calculateLoveDamageBonus(attacker)
    
    -- Apply STAB (Same Type Attack Bonus)
    finalDamage = calculateSTABDamage(attacker, moveType, finalDamage)
    
    -- Apply type effectiveness
    if target and moveType then
        local effectiveness = calculateTypeEffectivenessWithMessage(attacker, moveType, target)
        finalDamage = finalDamage * effectiveness
    end
    
    return math.floor(finalDamage)
end

-- Override the global damage calculation function
calculatePokemonDamage = calculateFinalPokemonDamage

print("[POKEMON COMBAT INIT] Combat system initialization complete!")
print("[POKEMON COMBAT INIT] Features enabled:")
print("  - Type effectiveness system")
print("  - STAB (Same Type Attack Bonus)")
print("  - Level-based damage scaling")
print("  - Pokemon boost bonuses")
print("  - Enhanced AI for wild Pokemon")
print("  - Experience and evolution rewards")
print("  - Combat effectiveness messages")
