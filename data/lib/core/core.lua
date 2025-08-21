-- Pokemon Combat Core System Initialization
-- This file loads all combat-related systems

-- Load combat configuration and functions
dofile('data/lib/core/pokemon_combat.lua')

-- Core Pokemon System loader

-- Load PokeDashPota combat compatibility functions
dofile('data/lib/core/combat_compat.lua')

-- Load Pokemon combat system
dofile('data/lib/core/pokemon_combat.lua')

-- Load Pokemon moves system  
dofile('data/lib/core/pokemon_moves.lua')

-- Load Pokemon spawn system
dofile('data/lib/core/pokemon_spawn.lua')

-- Load Pokemon AI system
dofile('data/lib/core/pokemon_ai.lua')

-- Load Pokemon combat initialization
dofile('data/lib/core/pokemon_combat_init.lua')

print("[POKEMON CORE] All Pokemon systems loaded successfully!")
