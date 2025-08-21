-- Pokemon Configuration for Capture System
-- This file contains all the Pokemon data needed for the capture system

local pokemonConfig = {}

-- Valid Pokemon list (baseado no canary)
pokemonConfig.validPokemons = {
    ["bulbasaur"] = true,
    ["charmander"] = true,
    ["squirtle"] = true,
    ["pikachu"] = true,
    ["psyduck"] = true,
    ["magikarp"] = true,
    ["ditto"] = true,
    ["eevee"] = true,
    ["snorlax"] = true,
    ["mew"] = true
}

-- Corpse ID to Pokemon mapping
pokemonConfig.corpseMapping = {
    [2945] = "Bulbasaur",
    [2946] = "Charmander",
    [2947] = "Squirtle", 
    [2948] = "Pikachu",
    [2949] = "Psyduck",
    [2950] = "Magikarp",
    [2951] = "Ditto",
    [2952] = "Eevee",
    [2953] = "Snorlax",
    [2954] = "Mew"
    -- Add more Pokemon as needed
}

-- Pokemon base stats (used for calculations)
pokemonConfig.baseStats = {
    ["Bulbasaur"] = {hp = 45, attack = 49, defense = 49, specialAttack = 65, specialDefense = 65, speed = 45},
    ["Charmander"] = {hp = 39, attack = 52, defense = 43, specialAttack = 60, specialDefense = 50, speed = 65},
    ["Squirtle"] = {hp = 44, attack = 48, defense = 65, specialAttack = 50, specialDefense = 64, speed = 43},
    ["Pikachu"] = {hp = 35, attack = 55, defense = 40, specialAttack = 50, specialDefense = 50, speed = 90},
    ["Psyduck"] = {hp = 50, attack = 52, defense = 48, specialAttack = 65, specialDefense = 50, speed = 55},
    ["Magikarp"] = {hp = 20, attack = 10, defense = 55, specialAttack = 15, specialDefense = 20, speed = 80},
    ["Ditto"] = {hp = 48, attack = 48, defense = 48, specialAttack = 48, specialDefense = 48, speed = 48},
    ["Eevee"] = {hp = 55, attack = 55, defense = 50, specialAttack = 45, specialDefense = 65, speed = 55},
    ["Snorlax"] = {hp = 160, attack = 110, defense = 65, specialAttack = 65, specialDefense = 110, speed = 30},
    ["Mew"] = {hp = 100, attack = 100, defense = 100, specialAttack = 100, specialDefense = 100, speed = 100}
}

-- Pokemon types
pokemonConfig.types = {
    ["Bulbasaur"] = {"Grass", "Poison"},
    ["Charmander"] = {"Fire"},
    ["Squirtle"] = {"Water"},
    ["Pikachu"] = {"Electric"},
    ["Psyduck"] = {"Water"},
    ["Magikarp"] = {"Water"},
    ["Ditto"] = {"Normal"},
    ["Eevee"] = {"Normal"},
    ["Snorlax"] = {"Normal"},
    ["Mew"] = {"Psychic"}
}

-- Pokemon catch rates (higher = easier to catch)
pokemonConfig.catchRates = {
    ["Bulbasaur"] = 45,
    ["Charmander"] = 45,
    ["Squirtle"] = 45,
    ["Pikachu"] = 190,
    ["Psyduck"] = 190,
    ["Magikarp"] = 255,
    ["Ditto"] = 35,
    ["Eevee"] = 45,
    ["Snorlax"] = 25,
    ["Mew"] = 45
}

-- Possible abilities for each Pokemon
pokemonConfig.abilities = {
    ["Bulbasaur"] = {"Overgrow", "Chlorophyll"},
    ["Charmander"] = {"Blaze", "Solar Power"},
    ["Squirtle"] = {"Torrent", "Rain Dish"},
    ["Pikachu"] = {"Static", "Lightning Rod"},
    ["Psyduck"] = {"Damp", "Cloud Nine"},
    ["Magikarp"] = {"Swift Swim", "Rattled"},
    ["Ditto"] = {"Limber", "Imposter"},
    ["Eevee"] = {"Run Away", "Adaptability"},
    ["Snorlax"] = {"Immunity", "Thick Fat"},
    ["Mew"] = {"Synchronize"}
}

-- Shiny rates (1 in X chance)
pokemonConfig.shinyRates = {
    ["Bulbasaur"] = 4096,
    ["Charmander"] = 4096,
    ["Squirtle"] = 4096,
    ["Pikachu"] = 2048, -- Pikachu slightly more common shiny
    ["Psyduck"] = 4096,
    ["Magikarp"] = 1024, -- Magikarp easier shiny
    ["Ditto"] = 8192,   -- Ditto rarer shiny
    ["Eevee"] = 4096,
    ["Snorlax"] = 8192, -- Snorlax rarer shiny
    ["Mew"] = 1024      -- Mew guaranteed shiny (very rare Pokemon)
}

return pokemonConfig
