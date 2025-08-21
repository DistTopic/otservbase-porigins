-- Pokemon AI Enhancement
-- Makes wild Pokemon more aggressive and player Pokemon more responsive

function onThink(creature, interval)
    if not creature or not creature:isMonster() then
        return true
    end
    
    -- Check if this is a Pokemon
    local pokemonName = creature:getName()
    if not pokemonName then
        return true
    end
    
    local master = creature:getMaster()
    
    if not master then
        -- Wild Pokemon behavior
        handleWildPokemonAI(creature)
    else
        -- Player Pokemon behavior
        handlePlayerPokemonAI(creature, master)
    end
    
    return true
end

function handleWildPokemonAI(creature)
    if not creature then
        return false
    end
    
    -- Make wild Pokemon more aggressive
    local target = creature:getTarget()
    
    if not target then
        -- Search for nearby players to attack
        local spectators = Game.getSpectators(creature:getPosition(), false, true, 5, 5, 5, 5)
        local nearbyPlayers = {}
        
        for _, spectator in pairs(spectators) do
            if spectator:isPlayer() then
                table.insert(nearbyPlayers, spectator)
            end
        end
        
        if #nearbyPlayers > 0 then
            local randomPlayer = nearbyPlayers[math.random(#nearbyPlayers)]
            creature:setTarget(randomPlayer)
            
            -- Chance to call for help (spawn more of same type)
            if math.random(100) <= 10 then -- 10% chance
                callForHelp(creature, randomPlayer)
            end
        end
    else
        -- Already has target, be more aggressive
        local distance = creature:getPosition():getDistance(target:getPosition())
        
        -- If target is far, try to get closer faster
        if distance > 3 then
            local targetPos = target:getPosition()
            local creaturePos = creature:getPosition()
            
            -- Calculate direction to target
            local dx = targetPos.x - creaturePos.x
            local dy = targetPos.y - creaturePos.y
            
            -- Move towards target
            if math.abs(dx) > math.abs(dy) then
                if dx > 0 then
                    creature:move(DIRECTION_EAST)
                else
                    creature:move(DIRECTION_WEST)
                end
            else
                if dy > 0 then
                    creature:move(DIRECTION_SOUTH)
                else
                    creature:move(DIRECTION_NORTH)
                end
            end
        end
        
        -- Use moves more frequently when in combat
        local health = creature:getHealth()
        local maxHealth = creature:getMaxHealth()
        local healthPercent = (health / maxHealth) * 100
        
        -- If low health, try to flee or use desperate moves
        if healthPercent < 20 then
            if math.random(100) <= 30 then -- 30% chance to flee when low health
                creature:setTarget(nil)
                -- Try to move away from danger
                local fleeDirection = math.random(0, 3)
                creature:move(fleeDirection)
            end
        end
    end
    
    return true
end

function handlePlayerPokemonAI(creature, master)
    if not creature or not master then
        return false
    end
    
    -- Player Pokemon should assist their master
    local masterTarget = master:getTarget()
    local creatureTarget = creature:getTarget()
    
    -- If master has a target and Pokemon doesn't, target the same enemy
    if masterTarget and not creatureTarget then
        -- Make sure it's not targeting the master's own Pokemon
        if masterTarget:isMonster() then
            local targetMaster = masterTarget:getMaster()
            if not targetMaster or targetMaster ~= master then
                creature:setTarget(masterTarget)
            end
        elseif masterTarget:isPlayer() then
            -- Only target other players in PvP situations
            creature:setTarget(masterTarget)
        end
    end
    
    -- Stay close to master but not too close
    local masterPos = master:getPosition()
    local creaturePos = creature:getPosition()
    local distance = creaturePos:getDistance(masterPos)
    
    if distance > 4 then
        -- Too far from master, move closer
        local dx = masterPos.x - creaturePos.x
        local dy = masterPos.y - creaturePos.y
        
        if math.abs(dx) > math.abs(dy) then
            if dx > 0 then
                creature:move(DIRECTION_EAST)
            else
                creature:move(DIRECTION_WEST)
            end
        else
            if dy > 0 then
                creature:move(DIRECTION_SOUTH)
            else
                creature:move(DIRECTION_NORTH)
            end
        end
    end
    
    return true
end

function callForHelp(creature, threateningPlayer)
    if not creature or not threateningPlayer then
        return false
    end
    
    local pokemonName = creature:getName()
    local creaturePos = creature:getPosition()
    
    -- 10% chance to spawn another of the same type nearby
    if math.random(100) <= 10 then
        local helpPos = Position(
            creaturePos.x + math.random(-2, 2),
            creaturePos.y + math.random(-2, 2),
            creaturePos.z
        )
        
        local help = Game.createMonster(pokemonName, helpPos)
        if help then
            help:setTarget(threateningPlayer)
            threateningPlayer:sendTextMessage(MESSAGE_STATUS_CONSOLE_ORANGE, 
                string.format("Wild %s called for help!", pokemonName))
        end
    end
    
    return true
end

local pokemonAI = CreatureEvent("PokemonAI")
pokemonAI:onThink(onThink)
pokemonAI:register()