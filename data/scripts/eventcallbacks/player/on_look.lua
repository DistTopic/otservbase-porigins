function Item.isPokeball(self)
    local itemId = self:getId()
    local pokeballIds = {
        2389,
        2390,
        2391
    }
    
    for _, id in pairs(pokeballIds) do
        if itemId == id then
            return true
        end
    end
    return false
end

function findActivePokemonData(player, monsterName)
    local slots = {
        CONST_SLOT_HEAD, CONST_SLOT_NECKLACE, CONST_SLOT_BACKPACK, CONST_SLOT_ARMOR,
        CONST_SLOT_RIGHT, CONST_SLOT_LEFT, CONST_SLOT_LEGS, CONST_SLOT_FEET, CONST_SLOT_RING,
        CONST_SLOT_AMMO
    }
    
    for _, slot in pairs(slots) do
        local item = player:getSlotItem(slot)
        if item then
            local pokemonData = checkItemForActivePokemon(item, monsterName)
            if pokemonData then
                return pokemonData
            end
        end
    end
    
    return nil
end

function checkItemForActivePokemon(item, monsterName)
    if not item then return nil end
    
    if item:isPokeball() then
        local pokemonName = item:getCustomAttribute("pokemonName")
        local isActive = item:getCustomAttribute("isActive") == "true"
        
        if pokemonName and pokemonName:lower() == monsterName:lower() and 
           (isActive or item:getId() == 2391 or item:getId() == 2390) then
            
            return {
                level = tonumber(item:getCustomAttribute("pokemonLevel")) or 1,
                nature = item:getCustomAttribute("pokemonNature") or "Unknown",
                ability = item:getCustomAttribute("pokemonAbility") or "Unknown",
                shiny = item:getCustomAttribute("pokemonShiny") == "true",
                perfection = tonumber(item:getCustomAttribute("pokemonPerfection")) or 0,
                ivs = {
                    hp = tonumber(item:getCustomAttribute("pokemonIVHP")) or 0,
                    attack = tonumber(item:getCustomAttribute("pokemonIVAttack")) or 0,
                    defense = tonumber(item:getCustomAttribute("pokemonIVDefense")) or 0,
                    specialAttack = tonumber(item:getCustomAttribute("pokemonIVSpecialAttack")) or 0,
                    specialDefense = tonumber(item:getCustomAttribute("pokemonIVSpecialDefense")) or 0,
                    speed = tonumber(item:getCustomAttribute("pokemonIVSpeed")) or 0
                }
            }
        end
    end
    
    if item:isContainer() then
        for i = 0, item:getSize() - 1 do
            local subItem = item:getItem(i)
            if subItem then
                local pokemonData = checkItemForActivePokemon(subItem, monsterName)
                if pokemonData then
                    return pokemonData
                end
            end
        end
    end
    
    return nil
end

function getPokemonDescription(thing, player, distance)
    local description = "You see " .. thing:getDescription(distance)
    
    if thing:isItem() then
    end
    
    if thing:isCreature() and thing:isMonster() then
        local monster = thing
        local pokemonLevel = monster:getCustomAttribute("pokemonLevel")
        local pokemonName = monster:getCustomAttribute("pokemonName")
        local pokemonNature = monster:getCustomAttribute("pokemonNature")
        local pokemonAbility = monster:getCustomAttribute("pokemonAbility")
        local pokemonShiny = monster:getCustomAttribute("pokemonShiny") == "true"
        local pokemonPerfection = tonumber(monster:getCustomAttribute("pokemonPerfection")) or 0
        
        if pokemonLevel and pokemonName then
            local ivHP = tonumber(monster:getCustomAttribute("pokemonIVHP")) or 0
            local ivAttack = tonumber(monster:getCustomAttribute("pokemonIVAttack")) or 0
            local ivDefense = tonumber(monster:getCustomAttribute("pokemonIVDefense")) or 0
            local ivSpecialAttack = tonumber(monster:getCustomAttribute("pokemonIVSpecialAttack")) or 0
            local ivSpecialDefense = tonumber(monster:getCustomAttribute("pokemonIVSpecialDefense")) or 0
            local ivSpeed = tonumber(monster:getCustomAttribute("pokemonIVSpeed")) or 0
            
            local master = monster:getMaster()
            local ownerText = ""
            if master and master:isPlayer() then
                ownerText = "\nOwner: " .. master:getName()
            end
            
            local shinyText = pokemonShiny and " ✨ (Shiny)" or ""
            local levelText = tonumber(pokemonLevel) or 1
            
            local displayName = monster:getCustomAttribute("displayName")
            local pokemonDisplayName = displayName or (pokemonName .. " [" .. levelText .. "]")
            
            local pokemonDescription = string.format(
                "You see %s%s\n" ..
                "Nature: %s | Ability: %s\n" ..
                "HP: %d/%d\n" ..
                "IVs - HP: %d, ATK: %d, DEF: %d\n" ..
                "SP.ATK: %d, SP.DEF: %d, SPD: %d\n" ..
                "Total: %d/186 (%.1f%% perfection)%s",
                pokemonDisplayName, shinyText,
                pokemonNature or "Unknown", pokemonAbility or "Unknown",
                monster:getHealth(), monster:getMaxHealth(),
                ivHP, ivAttack, ivDefense,
                ivSpecialAttack, ivSpecialDefense, ivSpeed,
                (ivHP + ivAttack + ivDefense + ivSpecialAttack + ivSpecialDefense + ivSpeed),
                pokemonPerfection,
                ownerText
            )
            
            description = pokemonDescription
        else
            local master = monster:getMaster()
            if master and master:isPlayer() then
                local pokemonData = findActivePokemonData(master, monster:getName())
                
                if pokemonData then
                    local shinyText = pokemonData.shiny and " ✨ (Shiny)" or ""
                    local ownerText = "\nOwner: " .. master:getName()
                    
                    local pokemonDescription = string.format(
                        "%s [Lv %d]%s\n" ..
                        "Nature: %s | Ability: %s\n" ..
                        "HP: %d/%d\n" ..
                        "IVs - HP: %d, ATK: %d, DEF: %d\n" ..
                        "SP.ATK: %d, SP.DEF: %d, SPD: %d\n" ..
                        "Total: %d/186 (%.1f%% perfection)%s",
                        monster:getName(), pokemonData.level, shinyText,
                        pokemonData.nature, pokemonData.ability,
                        monster:getHealth(), monster:getMaxHealth(),
                        pokemonData.ivs.hp, pokemonData.ivs.attack, pokemonData.ivs.defense,
                        pokemonData.ivs.specialAttack, pokemonData.ivs.specialDefense, pokemonData.ivs.speed,
                        (pokemonData.ivs.hp + pokemonData.ivs.attack + pokemonData.ivs.defense + 
                         pokemonData.ivs.specialAttack + pokemonData.ivs.specialDefense + pokemonData.ivs.speed),
                        pokemonData.perfection,
                        ownerText
                    )
                    
                    description = pokemonDescription
                else
                end
            else
            end
        end
    end
    
    if thing:isItem() and thing:isPokeball() then
        local pokemonName = thing:getCustomAttribute("pokemonName")
        local pokemonLevel = tonumber(thing:getCustomAttribute("pokemonLevel"))
        local pokemonNature = thing:getCustomAttribute("pokemonNature") or "Unknown"
        local pokemonAbility = thing:getCustomAttribute("pokemonAbility") or "Unknown"
        local pokemonShiny = thing:getCustomAttribute("pokemonShiny") == "true"
        local pokemonPerfection = tonumber(thing:getCustomAttribute("pokemonPerfection")) or 0
        local owner = thing:getCustomAttribute("owner")
        local ballType = thing:getCustomAttribute("ballType") or "Master Ball"
        
        local ivHP = tonumber(thing:getCustomAttribute("pokemonIVHP")) or 0
        local ivAttack = tonumber(thing:getCustomAttribute("pokemonIVAttack")) or 0
        local ivDefense = tonumber(thing:getCustomAttribute("pokemonIVDefense")) or 0
        local ivSpecialAttack = tonumber(thing:getCustomAttribute("pokemonIVSpecialAttack")) or 0
        local ivSpecialDefense = tonumber(thing:getCustomAttribute("pokemonIVSpecialDefense")) or 0
        local ivSpeed = tonumber(thing:getCustomAttribute("pokemonIVSpeed")) or 0

        if pokemonName and pokemonLevel and pokemonLevel > 0 then
            
            local shinyText = pokemonShiny and " ✨ (Shiny)" or ""
            local isOwner = owner and player:getName() == owner
            
            if isOwner then
                local pokemonDescription = string.format(
                    "%s\nIt contains a %s%s (Level %d)\n" ..
                    "Nature: %s | Ability: %s\n" ..
                    "IVs - HP: %d, ATK: %d, DEF: %d\n" ..
                    "SP.ATK: %d, SP.DEF: %d, SPD: %d\n" ..
                    "Total: %d/186 (%.1f%% perfection)\n" ..
                    "Captured with: %s",
                    description,
                    pokemonName, shinyText, pokemonLevel,
                    pokemonNature, pokemonAbility,
                    ivHP, ivAttack, ivDefense,
                    ivSpecialAttack, ivSpecialDefense, ivSpeed,
                    (ivHP + ivAttack + ivDefense + ivSpecialAttack + ivSpecialDefense + ivSpeed),
                    pokemonPerfection,
                    ballType
                )
                description = pokemonDescription
            else
                local ownerText = owner and ("It belongs to " .. owner .. ".") or "It belongs to someone."
                local pokemonDescription = string.format(
                    "%s\nIt contains a %s%s. Level: %d. %s",
                    description,
                    pokemonName, shinyText, pokemonLevel,
                    ownerText
                )
                description = pokemonDescription
            end
        else
        end
    end
    
    if thing:isPlayer() and thing ~= player then
        if thing:getAccountType() == ACCOUNT_TYPE_TUTOR then
            if thing:getSex() == PLAYERSEX_MALE then
                description = string.format("%s He is a Tutor.", description)
            else
                description = string.format("%s She is a Tutor.", description)
            end
        end
    end
    
    if thing:isPlayer() and thing == player then
        if thing:getAccountType() == ACCOUNT_TYPE_TUTOR then
            description = string.format("%s You are a Tutor.", description)
        end
    end
    
    return description
end

local callback = EventCallback("PlayerOnLookBaseEvent")

function callback.playerOnLook(player, inspectedThing, inspectedPosition, lookDistance)
    local description = getPokemonDescription(inspectedThing, player, lookDistance)
    
    player:sendTextMessage(MESSAGE_INFO_DESCR, description)
end

callback:register()