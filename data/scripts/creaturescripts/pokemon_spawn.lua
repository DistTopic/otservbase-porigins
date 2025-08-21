function onSpawn(creature, position)
    if not creature or not creature:isMonster() then
        return true
    end

    if _G.processPokemonSpawn then
        return _G.processPokemonSpawn(creature, position, false)
    else
        setPokemonTypes(creature)
        setPokemonCombatBehavior(creature)
        checkPokemonMoves(creature)
        return true
    end
end

function setPokemonTypes(creature)
    if not creature then
        return false
    end
    
    -- Get Pokemon name to determine types
    local pokemonName = creature:getName():lower()
    
    -- Pokemon type database - should be expanded
    local pokemonTypes = {
        -- Gen 1 Starters and evolutions
        bulbasaur = {"grass", "poison"},
        ivysaur = {"grass", "poison"},
        venusaur = {"grass", "poison"},
        
        charmander = {"fire", nil},
        charmeleon = {"fire", nil},
        charizard = {"fire", "flying"},
        
        squirtle = {"water", nil},
        wartortle = {"water", nil},
        blastoise = {"water", nil},
        
        -- Bug types
        caterpie = {"bug", nil},
        metapod = {"bug", nil},
        butterfree = {"bug", "flying"},
        weedle = {"bug", "poison"},
        kakuna = {"bug", "poison"},
        beedrill = {"bug", "poison"},
        
        -- Normal/Flying
        pidgey = {"normal", "flying"},
        pidgeotto = {"normal", "flying"},
        pidgeot = {"normal", "flying"},
        
        -- Normal
        rattata = {"normal", nil},
        raticate = {"normal", nil},
        
        -- Electric
        pikachu = {"electric", nil},
        raichu = {"electric", nil},
        
        -- Ground
        sandshrew = {"ground", nil},
        sandslash = {"ground", nil},
        
        -- Poison
        nidoran_f = {"poison", nil},
        nidorina = {"poison", nil},
        nidoqueen = {"poison", "ground"},
        nidoran_m = {"poison", nil},
        nidorino = {"poison", nil},
        nidoking = {"poison", "ground"},
        
        -- Fighting
        mankey = {"fighting", nil},
        primeape = {"fighting", nil},
        
        -- Fire
        growlithe = {"fire", nil},
        arcanine = {"fire", nil},
        
        -- Water
        psyduck = {"water", nil},
        golduck = {"water", nil},
        
        -- Psychic
        abra = {"psychic", nil},
        kadabra = {"psychic", nil},
        alakazam = {"psychic", nil},
        
        -- Rock/Ground
        geodude = {"rock", "ground"},
        graveler = {"rock", "ground"},
        golem = {"rock", "ground"},
        
        -- Ghost/Poison
        gastly = {"ghost", "poison"},
        haunter = {"ghost", "poison"},
        gengar = {"ghost", "poison"}
    }
    
    local types = pokemonTypes[pokemonName]
    if types then
        creature:setCustomAttribute("pokemonType1", types[1])
        if types[2] then
            creature:setCustomAttribute("pokemonType2", types[2])
        end
        
        print(string.format("[POKEMON TYPES] Set %s types: %s%s", 
            creature:getName(), 
            types[1], 
            types[2] and (", " .. types[2]) or ""))
    else
        -- Default to normal type
        creature:setCustomAttribute("pokemonType1", "normal")
        print(string.format("[POKEMON TYPES] Unknown Pokemon %s, defaulting to Normal type", creature:getName()))
    end
    
    return true
end

function setPokemonCombatBehavior(creature)
    if not creature then
        return false
    end
    
    local master = creature:getMaster()
    
    if not master then
        -- Wild Pokemon: more aggressive
        creature:setFollowCreature(nil)
        
        -- Set higher chase distance for wild Pokemon
        local spectators = Game.getSpectators(creature:getPosition(), false, true, 8, 8, 8, 8)
        for _, spectator in pairs(spectators) do
            if spectator:isPlayer() then
                creature:setTarget(spectator)
                break
            end
        end
    else
        -- Player Pokemon: follow master and assist in combat
        creature:setFollowCreature(master)
    end
    
    return true
end

-- Register the event using EventCallback instead of CreatureEvent
-- Since onSpawn is not supported in CreatureEvent for porigins-server
-- The main spawn system is now handled by eventcallbacks/monster/pokemon_spawn_system.lua