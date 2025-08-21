-- Pokemon Combat System Configuration based on PokeDashPota
-- Combat constants and damage multipliers

maxBoost = 50
summonMaxLevel = 200 -- maximum level of pokes
maxVitamins = 10
shinyChance = 2

-- Movement/spell words
moveWords = {"m1", "m2", "m3", "m4", "m5", "m6", "m7", "m8", "m9", "m10", "m11", "m12"}

-- Damage multipliers for different move types
damageMultiplierMoves = {
    areawaves = 2.75, 
    singletargetweak = 2.0, 
    singletarget = 3.5, 
    singletargetstrong = 4.0, 
    areatarget = 3.0, 
    frontlinear = 5.0, 
    frontarea = 4.0, 
    passive = 3.0, 
    ultimate = 6.0
}

-- Combat buff multipliers
summonLevelDamageBuff = 0.008 -- buff due to summon's level
playerLevelDamageBuff = 0.0005 -- buff due to player's level
summonBoostDamageBuff = 0.008 -- buff due to summon's boost
summonLoveDamageBuff = 0.0002 -- buff due to summon's love
vitaminStatusBuff = 1.2
hunterDamageBuff = 1.1
blockerHealthBuff = 1.25
catcherCatchBuff = 1.1
explorerExperienceBuff = 1.15
healerHealBuff = 2.0

-- Combat storages
storageDelay = 1000
storageDelayBag = 1001
baseStorageTries = 61000
baseStorageCatches = 64000
baseStorageDex = 67000
baseStorageMove = 45000

-- Player states
storageRide = 5000
storageFly = 5001
storageSurf = 5002
storageEvolving = 5003
storageTutorial = 5004
storageDelayTeleport = 5005
storageBike = 5006
storageDelayDesbugar = 5007
storageDive = 5008
storageAutoLoot = 5009
storageBagEvent = 5010
storageArenaEvent = 5011
storageSoccerEvent = 5012

-- Type effectiveness chart (Pokemon type weaknesses/resistances)
typeChart = {
    -- Normal type
    normal = {
        fighting = 2.0, -- weak to fighting
        ghost = 0.0 -- immune to ghost
    },
    
    -- Fire type
    fire = {
        water = 2.0, ground = 2.0, rock = 2.0, -- weak to
        fire = 0.5, grass = 0.5, ice = 0.5, bug = 0.5, steel = 0.5 -- resistant to
    },
    
    -- Water type
    water = {
        electric = 2.0, grass = 2.0, -- weak to
        fire = 0.5, water = 0.5, ice = 0.5, steel = 0.5 -- resistant to
    },
    
    -- Electric type
    electric = {
        ground = 2.0, -- weak to
        electric = 0.5, flying = 0.5, steel = 0.5 -- resistant to
    },
    
    -- Grass type
    grass = {
        fire = 2.0, ice = 2.0, poison = 2.0, flying = 2.0, bug = 2.0, -- weak to
        water = 0.5, electric = 0.5, grass = 0.5, ground = 0.5 -- resistant to
    },
    
    -- Ice type
    ice = {
        fire = 2.0, fighting = 2.0, rock = 2.0, steel = 2.0, -- weak to
        ice = 0.5 -- resistant to
    },
    
    -- Fighting type
    fighting = {
        flying = 2.0, psychic = 2.0, -- weak to
        bug = 0.5, rock = 0.5, dark = 0.5 -- resistant to
    },
    
    -- Poison type
    poison = {
        ground = 2.0, psychic = 2.0, -- weak to
        grass = 0.5, fighting = 0.5, poison = 0.5, bug = 0.5 -- resistant to
    },
    
    -- Ground type
    ground = {
        water = 2.0, grass = 2.0, ice = 2.0, -- weak to
        poison = 0.5, rock = 0.5, -- resistant to
        electric = 0.0 -- immune to electric
    },
    
    -- Flying type
    flying = {
        electric = 2.0, ice = 2.0, rock = 2.0, -- weak to
        grass = 0.5, fighting = 0.5, bug = 0.5, -- resistant to
        ground = 0.0 -- immune to ground
    },
    
    -- Psychic type
    psychic = {
        bug = 2.0, ghost = 2.0, dark = 2.0, -- weak to
        fighting = 0.5, psychic = 0.5 -- resistant to
    },
    
    -- Bug type
    bug = {
        fire = 2.0, flying = 2.0, rock = 2.0, -- weak to
        grass = 0.5, fighting = 0.5, ground = 0.5 -- resistant to
    },
    
    -- Rock type
    rock = {
        water = 2.0, grass = 2.0, fighting = 2.0, ground = 2.0, steel = 2.0, -- weak to
        normal = 0.5, fire = 0.5, poison = 0.5, flying = 0.5 -- resistant to
    },
    
    -- Ghost type
    ghost = {
        ghost = 2.0, dark = 2.0, -- weak to
        poison = 0.5, bug = 0.5, -- resistant to
        normal = 0.0, fighting = 0.0 -- immune to normal and fighting
    },
    
    -- Dragon type
    dragon = {
        ice = 2.0, dragon = 2.0, -- weak to
        fire = 0.5, water = 0.5, electric = 0.5, grass = 0.5 -- resistant to
    },
    
    -- Dark type
    dark = {
        fighting = 2.0, bug = 2.0, -- weak to
        ghost = 0.5, dark = 0.5, -- resistant to
        psychic = 0.0 -- immune to psychic
    },
    
    -- Steel type
    steel = {
        fire = 2.0, fighting = 2.0, ground = 2.0, -- weak to
        normal = 0.5, grass = 0.5, ice = 0.5, flying = 0.5, psychic = 0.5, bug = 0.5, rock = 0.5, dragon = 0.5, steel = 0.5, -- resistant to
        poison = 0.0 -- immune to poison
    }
}

-- Function to get type effectiveness
function getTypeEffectiveness(attackType, defenderType1, defenderType2)
    if not attackType or not defenderType1 then
        return 1.0
    end
    
    local effectiveness = 1.0
    
    -- Check first type
    if typeChart[defenderType1] and typeChart[defenderType1][attackType] then
        effectiveness = effectiveness * typeChart[defenderType1][attackType]
    end
    
    -- Check second type if exists
    if defenderType2 and typeChart[defenderType2] and typeChart[defenderType2][attackType] then
        effectiveness = effectiveness * typeChart[defenderType2][attackType]
    end
    
    return effectiveness
end

-- Function to calculate level-based damage bonus
function calculateLevelDamageBonus(creature)
    local level = creature:getLevel() or 1
    return 1 + (level * summonLevelDamageBuff)
end

-- Function to calculate boost damage bonus
function calculateBoostDamageBonus(creature)
    local boost = creature:getCustomAttribute("pokemonBoost") or 0
    return 1 + (boost * summonBoostDamageBuff)
end

-- Function to calculate love damage bonus
function calculateLoveDamageBonus(creature)
    local love = creature:getCustomAttribute("pokemonLove") or 0
    return 1 + (love * summonLoveDamageBuff)
end

-- Function to calculate final damage with all bonuses
function calculatePokemonDamage(attacker, baseDamage, moveType, target)
    if not attacker or not baseDamage then
        return baseDamage or 0
    end
    
    local finalDamage = baseDamage
    
    -- Apply level bonus
    finalDamage = finalDamage * calculateLevelDamageBonus(attacker)
    
    -- Apply boost bonus
    finalDamage = finalDamage * calculateBoostDamageBonus(attacker)
    
    -- Apply love bonus
    finalDamage = finalDamage * calculateLoveDamageBonus(attacker)
    
    -- Apply type effectiveness if target exists
    if target and moveType then
        local targetType1 = target:getCustomAttribute("pokemonType1") or "normal"
        local targetType2 = target:getCustomAttribute("pokemonType2")
        
        local effectiveness = getTypeEffectiveness(moveType, targetType1, targetType2)
        finalDamage = finalDamage * effectiveness
        
        -- Show effectiveness message
        if effectiveness > 1.0 then
            if target:isPlayer() then
                target:sendTextMessage(MESSAGE_STATUS_CONSOLE_BLUE, "It's super effective!")
            end
        elseif effectiveness < 1.0 and effectiveness > 0.0 then
            if target:isPlayer() then
                target:sendTextMessage(MESSAGE_STATUS_CONSOLE_BLUE, "It's not very effective...")
            end
        elseif effectiveness == 0.0 then
            if target:isPlayer() then
                target:sendTextMessage(MESSAGE_STATUS_CONSOLE_BLUE, "It doesn't affect the Pokemon!")
            end
        end
    end
    
    return math.floor(finalDamage)
end

-- Function to check if creature is a wild Pokemon
function isWildPokemon(creature)
    if not creature then return false end
    
    local master = creature:getMaster()
    return master == nil and creature:isMonster()
end

-- Function to check if creature is a player's Pokemon
function isPlayerPokemon(creature)
    if not creature then return false end
    
    local master = creature:getMaster()
    return master ~= nil and master:isPlayer() and creature:isMonster()
end

-- Function to make wild Pokemon aggressive
function makeWildPokemonAggressive(creature)
    if not creature or not isWildPokemon(creature) then
        return false
    end
    
    -- Set as hostile to all players
    creature:setTarget(nil)
    creature:searchTarget(TARGETSEARCH_ATTACKABLE)
    
    return true
end

-- Function to handle Pokemon AI behavior
function handlePokemonAI(creature)
    if not creature or not creature:isMonster() then
        return false
    end
    
    if isWildPokemon(creature) then
        -- Wild Pokemon behavior: aggressive or flee based on level difference
        local nearbyPlayers = {}
        local spectators = Game.getSpectators(creature:getPosition(), false, true, 5, 5, 5, 5)
        
        for _, spectator in pairs(spectators) do
            if spectator:isPlayer() then
                table.insert(nearbyPlayers, spectator)
            end
        end
        
        if #nearbyPlayers > 0 then
            local player = nearbyPlayers[math.random(#nearbyPlayers)]
            local playerLevel = player:getLevel()
            local creatureLevel = creature:getLevel()
            
            -- If player level is much higher, Pokemon might flee
            if playerLevel > creatureLevel + 20 then
                if math.random(100) <= 30 then -- 30% chance to flee
                    creature:getPosition():sendMagicEffect(CONST_ME_TELEPORT)
                    creature:remove()
                    return true
                end
            end
            
            -- Otherwise, become aggressive
            creature:setTarget(player)
        end
    elseif isPlayerPokemon(creature) then
        -- Player Pokemon behavior: protect master and attack targets
        local master = creature:getMaster()
        if master then
            local masterTarget = master:getTarget()
            if masterTarget and masterTarget ~= creature then
                creature:setTarget(masterTarget)
            end
        end
    end
    
    return true
end

-- Function to handle Pokemon evolution after combat
function checkEvolutionAfterCombat(creature, experience)
    if not creature or not isPlayerPokemon(creature) then
        return false
    end
    
    local currentLevel = creature:getLevel()
    local master = creature:getMaster()
    
    if not master then
        return false
    end
    
    -- Add experience and check for level up
    local newExperience = creature:getExperience() + experience
    creature:setExperience(newExperience)
    
    -- Check if level increased enough for evolution
    local newLevel = creature:getLevel()
    if newLevel > currentLevel then
        master:sendTextMessage(MESSAGE_STATUS_CONSOLE_BLUE, 
            string.format("%s gained a level! Now level %d.", creature:getName(), newLevel))
        
        -- Check for evolution possibilities
        -- This would connect to the evolution system
        checkPokemonEvolution(creature, master)
    end
    
    return true
end

-- Function to handle combat rewards
function handleCombatRewards(winner, loser)
    if not winner or not loser then
        return false
    end
    
    local baseExp = 50
    local levelBonus = loser:getLevel() * 2
    local totalExp = baseExp + levelBonus
    
    if isPlayerPokemon(winner) then
        -- Player Pokemon wins against wild Pokemon
        if isWildPokemon(loser) then
            checkEvolutionAfterCombat(winner, totalExp)
            
            local master = winner:getMaster()
            if master then
                master:sendTextMessage(MESSAGE_STATUS_CONSOLE_BLUE, 
                    string.format("%s gained %d experience points!", winner:getName(), totalExp))
            end
        end
    end
    
    return true
end

print("[POKEMON COMBAT] Pokemon combat system loaded successfully!")
