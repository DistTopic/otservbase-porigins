-- Pokemon Combat Events
-- Handles Pokemon death, rewards, and evolution

function onDeath(creature, corpse, killer, mostDamageKiller, lastHitUnjustified, mostDamageUnjustified)
    if not creature or not creature:isMonster() then
        return true
    end
    
    -- Check if this is a Pokemon
    local pokemonName = creature:getName()
    if not pokemonName then
        return true
    end
    
    print(string.format("[POKEMON COMBAT] Pokemon %s died", pokemonName))
    
    -- Handle rewards if killer exists
    if killer and killer:isCreature() then
        handlePokemonDeathRewards(creature, killer)
    end
    
    -- Handle experience for player Pokemon
    if mostDamageKiller and mostDamageKiller:isMonster() then
        local master = mostDamageKiller:getMaster()
        if master and master:isPlayer() then
            giveExperienceReward(mostDamageKiller, creature)
        end
    end
    
    return true
end

function handlePokemonDeathRewards(deadPokemon, killer)
    if not deadPokemon or not killer then
        return false
    end
    
    local deadLevel = deadPokemon:getLevel()
    local baseExp = 50 + (deadLevel * 2)
    
    -- If killer is a player Pokemon
    if killer:isMonster() then
        local master = killer:getMaster()
        if master and master:isPlayer() then
            giveExperienceReward(killer, deadPokemon)
            
            -- Show message to player
            master:sendTextMessage(MESSAGE_STATUS_CONSOLE_BLUE, 
                string.format("%s defeated %s and gained experience!", killer:getName(), deadPokemon:getName()))
        end
    elseif killer:isPlayer() then
        -- Player killed wild Pokemon (maybe for capture)
        killer:sendTextMessage(MESSAGE_STATUS_CONSOLE_BLUE, 
            string.format("You defeated wild %s!", deadPokemon:getName()))
    end
    
    return true
end

function giveExperienceReward(winnerPokemon, loserPokemon)
    if not winnerPokemon or not loserPokemon then
        return false
    end
    
    local loserLevel = loserPokemon:getLevel()
    local baseExp = 50 + (loserLevel * 3)
    
    -- Add experience
    local currentExp = winnerPokemon:getExperience()
    winnerPokemon:addExperience(baseExp)
    
    local master = winnerPokemon:getMaster()
    if master then
        master:sendTextMessage(MESSAGE_STATUS_CONSOLE_BLUE, 
            string.format("%s gained %d experience points!", winnerPokemon:getName(), baseExp))
        
        -- Check for level up
        local newLevel = winnerPokemon:getLevel()
        local oldLevel = math.floor(currentExp / 100) + 1 -- Simple level calculation
        
        if newLevel > oldLevel then
            master:sendTextMessage(MESSAGE_STATUS_CONSOLE_BLUE, 
                string.format("%s reached level %d!", winnerPokemon:getName(), newLevel))
            
            -- Check for evolution
            checkEvolutionAfterLevelUp(winnerPokemon)
        end
    end
    
    return true
end

function checkEvolutionAfterLevelUp(pokemon)
    if not pokemon then
        return false
    end
    
    local master = pokemon:getMaster()
    if not master then
        return false
    end
    
    local pokemonName = pokemon:getName():lower()
    local currentLevel = pokemon:getLevel()
    
    local evolutionData = {
        bulbasaur = {level = 16, evolves_to = "Ivysaur"},
        ivysaur = {level = 32, evolves_to = "Venusaur"},
        charmander = {level = 16, evolves_to = "Charmeleon"},
        charmeleon = {level = 36, evolves_to = "Charizard"},
        squirtle = {level = 16, evolves_to = "Wartortle"},
        wartortle = {level = 36, evolves_to = "Blastoise"}
    }
    
    local evolution = evolutionData[pokemonName]
    if evolution and currentLevel >= evolution.level then
        master:sendTextMessage(MESSAGE_STATUS_CONSOLE_BLUE, 
            string.format("%s is ready to evolve into %s!", pokemon:getName(), evolution.evolves_to))
        
        -- Here you would trigger the evolution system
        -- This connects to the existing pokeball evolution system
    end
    
    return true
end

local pokemonDeath = CreatureEvent("PokemonDeath")
pokemonDeath:onDeath(onDeath)
pokemonDeath:register()