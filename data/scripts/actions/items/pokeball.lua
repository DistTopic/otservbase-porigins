local pokeball = Action()

STORAGE_FIRST_POKEMON_CAPTURED = 65001
STORAGE_FIRST_SHINY_CAPTURED = 65002
STORAGE_PERFECT_POKEMON_CAPTURED = 65003
STORAGE_TOTAL_POKEMON_CAPTURED = 65004
STORAGE_BEING_CAPTURED = 65005

POKEBALL_NORMAL = 11826
POKEBALL_GREAT = 11832
POKEBALL_ULTRA = 11835
POKEBALL_MASTER = 2389

CONST_ME_NONE = 0
CONST_ME_DRAWBLOOD = 1
CONST_ME_LOSEENERGY = 2
CONST_ME_POFF = 3
CONST_ME_BLOCKHIT = 4
CONST_ME_EXPLOSIONAREA = 5
CONST_ME_EXPLOSIONHIT = 6
CONST_ME_FIREAREA = 7
CONST_ME_YELLOW_RINGS = 8
CONST_ME_GREEN_RINGS = 9
CONST_ME_HITAREA = 10
CONST_ME_TELEPORT = 11
CONST_ME_ENERGYHIT = 12
CONST_ME_MAGIC_BLUE = 13
CONST_ME_MAGIC_RED = 14
CONST_ME_MAGIC_GREEN = 15
CONST_ME_HITBYFIRE = 16
CONST_ME_HITBYPOISON = 17
CONST_ME_MORTAREA = 18
CONST_ME_SOUND_GREEN = 19
CONST_ME_SOUND_RED = 20
CONST_ME_POISONAREA = 21
CONST_ME_SOUND_YELLOW = 22
CONST_ME_SOUND_PURPLE = 23
CONST_ME_SOUND_BLUE = 24
CONST_ME_SOUND_WHITE = 25
CONST_ME_BUBBLES = 26
CONST_ME_CRAPS = 27
CONST_ME_GIFT_WRAPS = 28
CONST_ME_FIREWORK_YELLOW = 29
CONST_ME_FIREWORK_RED = 30
CONST_ME_FIREWORK_BLUE = 31
CONST_ME_STUN = 32
CONST_ME_SLEEP = 33
CONST_ME_WATERCREATURE = 34
CONST_ME_GROUNDSHAKER = 35
CONST_ME_HEARTS = 36
CONST_ME_FIREATTACK = 37
CONST_ME_ENERGYAREA = 38
CONST_ME_SMALLCLOUDS = 39
CONST_ME_HOLYDAMAGE = 40
CONST_ME_BIGCLOUDS = 41
CONST_ME_ICEAREA = 42
CONST_ME_ICETORNADO = 43
CONST_ME_ICEATTACK = 44
CONST_ME_STONES = 45
CONST_ME_SMALLPLANTS = 46
CONST_ME_CARNIPHILA = 47
CONST_ME_PURPLEENERGY = 48
CONST_ME_YELLOWENERGY = 49
CONST_ME_HOLYAREA = 50

CONST_ANI_NONE = 0
CONST_ANI_SPEAR = 1
CONST_ANI_BOLT = 2
CONST_ANI_ARROW = 3
CONST_ANI_FIRE = 4
CONST_ANI_ENERGY = 5
CONST_ANI_POISONARROW = 6
CONST_ANI_BURSTARROW = 7
CONST_ANI_THROWINGSTAR = 8
CONST_ANI_THROWINGKNIFE = 9
CONST_ANI_SMALLSTONE = 10
CONST_ANI_DEATH = 11
CONST_ANI_LARGEROCK = 12
CONST_ANI_SNOWBALL = 13
CONST_ANI_POWERBOLT = 14
CONST_ANI_POISON = 15

local pokemonConfig = dofile(CORE_DIRECTORY .. "/lib/pokemon_config.lua")
local captureStats = dofile(CORE_DIRECTORY .. "/lib/capture_stats.lua")

local ballConfig = {
    [11826] = {
        key = "pokeball",
        name = "Poke Ball",
        chanceMultiplier = 1.0,
        usedOn = 2390,
        usedOff = 2391,
        emptyId = 11826
    },
    [11832] = {
        key = "greatball",
        name = "Great Ball",
        chanceMultiplier = 1.5,
        usedOn = 2390,
        usedOff = 2391,
        emptyId = 11832
    },
    [11835] = {
        key = "ultraball",
        name = "Ultra Ball",
        chanceMultiplier = 2.0,
        usedOn = 2390,
        usedOff = 2391,
        emptyId = 11835
    },
    [2389] = {
        key = "masterball",
        name = "Master Ball",
        chanceMultiplier = 100.0,
        usedOn = 2390,
        usedOff = 2391,
        emptyId = 2389
    }
}

function getBallKey(itemId)
    local config = ballConfig[itemId]
    return config and config.key or "pokeball"
end

function getBallInfo(ballKey)
    for id, config in pairs(ballConfig) do
        if config.key == ballKey then
            return config
        end
    end
    return ballConfig[11826]
end

function hasSummons(player)
    local summons = player:getSummons()
    return summons and #summons > 0
end

local natures = {
    "Hardy", "Lonely", "Brave", "Adamant", "Naughty", "Bold", "Docile", "Relaxed", "Impish", "Lax",
    "Timid", "Hasty", "Serious", "Jolly", "Naive", "Modest", "Mild", "Quiet", "Bashful", "Rash",
    "Calm", "Gentle", "Sassy", "Careful", "Quirky"
}

local abilities = {
    "Overgrow", "Blaze", "Torrent", "Shield Dust", "Run Away", "Keen Eye", "Tangled Feet",
    "Big Pecks", "Guts", "Hustle", "Intimidate", "Static", "Flash Fire", "Water Absorb"
}

function generateIVs()
    return {
        hp = math.random(0, 31),
        attack = math.random(0, 31),
        defense = math.random(0, 31),
        specialAttack = math.random(0, 31),
        specialDefense = math.random(0, 31),
        speed = math.random(0, 31)
    }
end

function calculateIVPerfection(ivs)
    local total = ivs.hp + ivs.attack + ivs.defense + ivs.specialAttack + ivs.specialDefense + ivs.speed
    local maxTotal = 31 * 6
    return math.floor((total / maxTotal) * 100 * 10) / 10
end

function generateNature()
    return natures[math.random(1, #natures)]
end

function generateAbility(pokemonName)
    local possibleAbilities = pokemonConfig.abilities[pokemonName]
    if possibleAbilities and #possibleAbilities > 0 then
        return possibleAbilities[math.random(1, #possibleAbilities)]
    end
    return abilities[math.random(1, #abilities)]
end

function isPokemon(creatureName)
    local name = creatureName:lower()
    return pokemonConfig.validPokemons[name] or false
end

function isShiny(pokemonName)
    local shinyRate = pokemonConfig.shinyRates[pokemonName] or 4096
    return math.random(1, shinyRate) == 1
end

function doReleaseSummon(player, position, pokemonName, pokemonLevel, effectRelease, pokemonData)
    position:sendMagicEffect(effectRelease)
    local monster = Game.createMonster(pokemonName, position, false, false, player, pokemonLevel)
    if not monster then
        return false
    end
    monster:setPokemonLevel(pokemonLevel)
    local function updatePokemonName()
        local displayName = string.format("%s [%d]", pokemonName, pokemonLevel)
        if monster.setCustomName then
            monster:setCustomName(displayName)
        elseif monster.changeName then
            monster:changeName(displayName)
        else
            monster:setCustomAttribute("displayName", displayName)
            monster:setCustomAttribute("showLevelInName", "true")
        end
    end
    updatePokemonName()
    if pokemonData then
        monster:setCustomAttribute("pokemonLevel", pokemonLevel)
        monster:setCustomAttribute("pokemonName", pokemonName)
        monster:setCustomAttribute("pokemonNature", pokemonData.nature or "Unknown")
        monster:setCustomAttribute("pokemonAbility", pokemonData.ability or "Unknown")
        monster:setCustomAttribute("pokemonShiny", pokemonData.shiny and "true" or "false")
        monster:setCustomAttribute("pokemonPerfection", pokemonData.perfection or 0)
        monster:setCustomAttribute("pokemonIVHP", pokemonData.ivs.hp or 0)
        monster:setCustomAttribute("pokemonIVAttack", pokemonData.ivs.attack or 0)
        monster:setCustomAttribute("pokemonIVDefense", pokemonData.ivs.defense or 0)
        monster:setCustomAttribute("pokemonIVSpecialAttack", pokemonData.ivs.specialAttack or 0)
        monster:setCustomAttribute("pokemonIVSpecialDefense", pokemonData.ivs.specialDefense or 0)
        monster:setCustomAttribute("pokemonIVSpeed", pokemonData.ivs.speed or 0)
    else
        monster:setCustomAttribute("pokemonLevel", pokemonLevel)
        monster:setCustomAttribute("pokemonName", pokemonName)
    end
    monster:setTarget(nil)
    monster:setFollowCreature(nil)
    monster:setDropLoot(false)
    monster:setMaster(player)
    return true
end

function doRemoveSummon(player, effectRelease)
    local summons = player:getSummons()
    if not summons or #summons == 0 then return false end
    local summon = summons[1]
    local summonPos = summon:getPosition()
    local pokemonLevel = summon:getLevel()
    local pokemonName = summon:getCustomAttribute("pokemonName") or summon:getName()
    summon:cleanupCustomAttributes()
    summonPos:sendMagicEffect(effectRelease)
    player:removeSummon(summon)
    summon:remove()
    return true
end

function releaseOrReturnPokemon(player, item)
    local pokemonName = item:getCustomAttribute("pokemonName")
    if not pokemonName then
        player:sendCancelMessage("This pokeball is empty.")
        return false
    end
    local ballKey = getBallKey(item:getId())
    local ballInfo = getBallInfo(ballKey)
    local releaseEffect = CONST_ME_MAGIC_GREEN
    if ballKey == "greatball" then
        releaseEffect = CONST_ME_MAGIC_BLUE
    elseif ballKey == "ultraball" then
        releaseEffect = CONST_ME_MAGIC_RED
    elseif ballKey == "masterball" then
        releaseEffect = CONST_ME_FIREWORK_BLUE
    end
    if hasSummons(player) then
        local pokemonLevel = tonumber(item:getCustomAttribute("pokemonLevel")) or 5
        if doRemoveSummon(player, releaseEffect) then
            item:transform(ballInfo.usedOn)
            player:sendTextMessage(MESSAGE_STATUS_SMALL,
                string.format("%s (level %d) returned to the pokeball.", pokemonName, pokemonLevel))
            return true
        else
            player:sendCancelMessage("Failed to return Pokemon to pokeball.")
            return false
        end
    else
        local pokemonLevel = tonumber(item:getCustomAttribute("pokemonLevel")) or 5
        if pokemonLevel > player:getLevel() then
            player:sendCancelMessage(string.format("You need level %d to release this Pokemon.", pokemonLevel))
            return false
        end
        local pokemonData = {
            level = pokemonLevel,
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
        if doReleaseSummon(player, player:getPosition(), pokemonName, pokemonLevel, releaseEffect, pokemonData) then
            if ballInfo.usedOff then
                item:transform(ballInfo.usedOff)
            else
                item:setCustomAttribute("isActive", "true")
            end
            player:sendTextMessage(MESSAGE_STATUS_CONSOLE_BLUE,
                string.format("Go, %s! (level %d)", pokemonName, pokemonLevel))
            local shiny = item:getCustomAttribute("pokemonShiny") == "true"
            local nature = item:getCustomAttribute("pokemonNature") or "Unknown"
            local shinyText = shiny and " ✨" or ""
            player:sendTextMessage(MESSAGE_STATUS_SMALL,
                string.format("%s%s (Level %d, %s nature) is ready to battle!",
                pokemonName, shinyText, pokemonLevel, nature))
            return true
        else
            player:sendCancelMessage("Failed to release Pokemon from pokeball.")
            return false
        end
    end
end

function generatePokemonGUID()
    local chars = "0123456789abcdef"
    local uuid = ""
    for i = 1, 32 do
        if i == 9 or i == 13 or i == 17 or i == 21 then
            uuid = uuid .. "-"
        end
        local randomIndex = math.random(1, #chars)
        uuid = uuid .. chars:sub(randomIndex, randomIndex)
    end
    return uuid
end

function addPokemonCapture(playerName, pokemonName, ballType, success)
end

function sendPokeballAnimation(fromPos, toPos, ballType)
    addEvent(function()
        Position(toPos):sendMagicEffect(CONST_ME_POFF)
    end, 500)
end

function sendCaptureAttemptAnimation(position, attempts)
    for i = 1, attempts do
        addEvent(function()
            Position(position):sendMagicEffect(CONST_ME_BLOCKHIT)
            addEvent(function()
                Position(position):sendMagicEffect(CONST_ME_SOUND_YELLOW)
            end, 300)
        end, i * 1000)
    end
end

function sendCaptureSuccessAnimation(position, isShiny)
    local primaryEffect = isShiny and CONST_ME_FIREWORK_YELLOW or CONST_ME_MAGIC_GREEN
    local secondaryEffect = isShiny and CONST_ME_FIREWORK_BLUE or CONST_ME_GREEN_RINGS
    Position(position):sendMagicEffect(primaryEffect)
    addEvent(function()
        Position(position):sendMagicEffect(secondaryEffect)
    end, 300)
    if isShiny then
        addEvent(function()
            Position(position):sendMagicEffect(CONST_ME_FIREWORK_RED)
        end, 600)
        addEvent(function()
            Position(position):sendMagicEffect(CONST_ME_HEARTS)
        end, 900)
    end
    addEvent(function()
        Position(position):sendMagicEffect(CONST_ME_SOUND_GREEN)
    end, 150)
end

function sendCaptureFailAnimation(position)
    Position(position):sendMagicEffect(CONST_ME_POFF)
    addEvent(function()
        Position(position):sendMagicEffect(CONST_ME_SOUND_RED)
    end, 200)
    addEvent(function()
        Position(position):sendMagicEffect(CONST_ME_SMALLCLOUDS)
    end, 400)
end

function notifyNearbyPlayers(position, message, isShiny)
    if isShiny then
        Game.broadcastMessage(message, MESSAGE_EVENT_ADVANCE)
    end
end

function checkAndRewardAchievements(player, pokemonData)
    local playerName = player:getName()
    if not player:getStorageValue(STORAGE_FIRST_POKEMON_CAPTURED) or player:getStorageValue(STORAGE_FIRST_POKEMON_CAPTURED) == 0 then
        player:setStorageValue(STORAGE_FIRST_POKEMON_CAPTURED, 1)
        player:sendTextMessage(MESSAGE_EVENT_ADVANCE, "Achievement unlocked: First Pokemon Trainer!")
        player:getPosition():sendMagicEffect(CONST_ME_FIREWORK_BLUE)
    end
    if pokemonData.shiny then
        if not player:getStorageValue(STORAGE_FIRST_SHINY_CAPTURED) or player:getStorageValue(STORAGE_FIRST_SHINY_CAPTURED) == 0 then
            player:setStorageValue(STORAGE_FIRST_SHINY_CAPTURED, 1)
            player:sendTextMessage(MESSAGE_EVENT_ADVANCE, "Achievement unlocked: Shiny Hunter!")
            player:getPosition():sendMagicEffect(CONST_ME_FIREWORK_YELLOW)
            Game.broadcastMessage(playerName .. " caught their first shiny Pokemon: " .. pokemonData.name .. "! ✨", MESSAGE_STATUS_WARNING)
        end
    end
    if pokemonData.perfection == 100 then
        if not player:getStorageValue(STORAGE_PERFECT_POKEMON_CAPTURED) or player:getStorageValue(STORAGE_PERFECT_POKEMON_CAPTURED) == 0 then
            player:setStorageValue(STORAGE_PERFECT_POKEMON_CAPTURED, 1)
            player:sendTextMessage(MESSAGE_EVENT_ADVANCE, "Achievement unlocked: Perfect Specimen!")
            player:getPosition():sendMagicEffect(CONST_ME_HEARTS)
            Game.broadcastMessage(playerName .. " caught a perfect IV Pokemon: " .. pokemonData.name .. "! (100% IVs)", MESSAGE_STATUS_WARNING)
        end
    end
    local totalCaptured = (player:getStorageValue(STORAGE_TOTAL_POKEMON_CAPTURED) or 0) + 1
    player:setStorageValue(STORAGE_TOTAL_POKEMON_CAPTURED, totalCaptured)
    if totalCaptured == 100 then
        player:sendTextMessage(MESSAGE_EVENT_ADVANCE, "Achievement unlocked: Pokemon Master! (100 Pokemon captured)")
        player:getPosition():sendMagicEffect(CONST_ME_FIREWORK_RED)
    end
end

function sendCaptureToBackend(playerName, pokemonData)
    local eventData = {
        type = "pokemon_capture",
        playerName = playerName,
        pokemon = pokemonData
    }
    Game.broadcastMessage("[POKEMON_CAPTURE]" .. playerName .. ":" .. pokemonData.guid, MESSAGE_EVENT_ADVANCE)
end

function doAddPokeball(player, pokemonName, pokemonLevel, ballKey, ivs, nature, ability, shiny)
    local ballInfo = getBallInfo(ballKey)
    local addBall = player:addItem(ballInfo.usedOn, 1)
    if not addBall then
        return false, nil
    end
    if not addBall:isItem() then
        return false, nil
    end
    local pokemonGUID = generatePokemonGUID()
    local pokemonData = {
        guid = pokemonGUID,
        name = pokemonName,
        level = pokemonLevel,
        nature = nature,
        ability = ability,
        shiny = shiny,
        ivs = ivs,
        perfection = calculateIVPerfection(ivs),
        ballType = ballInfo.name,
        capturedAt = os.time(),
        health = 100
    }
    addBall:setCustomAttribute("pokemonGUID", pokemonGUID)
    addBall:setCustomAttribute("pokemonName", pokemonName)
    addBall:setCustomAttribute("pokemonLevel", pokemonLevel)
    addBall:setCustomAttribute("pokemonNature", nature)
    addBall:setCustomAttribute("pokemonAbility", ability)
    addBall:setCustomAttribute("pokemonShiny", shiny and "true" or "false")
    addBall:setCustomAttribute("pokemonIVHP", ivs.hp)
    addBall:setCustomAttribute("pokemonIVAttack", ivs.attack)
    addBall:setCustomAttribute("pokemonIVDefense", ivs.defense)
    addBall:setCustomAttribute("pokemonIVSpecialAttack", ivs.specialAttack)
    addBall:setCustomAttribute("pokemonIVSpecialDefense", ivs.specialDefense)
    addBall:setCustomAttribute("pokemonIVSpeed", ivs.speed)
    addBall:setCustomAttribute("pokemonPerfection", pokemonData.perfection)
    addBall:setCustomAttribute("ballType", ballInfo.name)
    addBall:setCustomAttribute("owner", player:getName())
    addBall:setCustomAttribute("capturedAt", os.time())
    local shinyIndicator = shiny and " ✨" or ""
    local pokeballDisplayName = string.format("%s [%s%s Lv.%d]",
        ballInfo.name, pokemonName, shinyIndicator, pokemonLevel)
    addBall:setCustomAttribute("displayName", pokeballDisplayName)
    local shinyText = shiny and " ✨ (Shiny)" or ""
    local description = string.format(
        "Contains a %s%s (Level %d)\n" ..
        "Nature: %s | Ability: %s\n" ..
        "IVs - HP: %d, ATK: %d, DEF: %d\n" ..
        "SP.ATK: %d, SP.DEF: %d, SPD: %d\n" ..
        "Total: %d/186 (%.1f%% perfection)\n" ..
        "Captured with: %s",
        pokemonName, shinyText, pokemonLevel,
        nature, ability,
        ivs.hp, ivs.attack, ivs.defense,
        ivs.specialAttack, ivs.specialDefense, ivs.speed,
        ivs.hp + ivs.attack + ivs.defense + ivs.specialAttack + ivs.specialDefense + ivs.speed,
        pokemonData.perfection,
        ballInfo.name
    )
    addBall:setAttribute(ITEM_ATTRIBUTE_DESCRIPTION, description)
    sendCaptureToBackend(player:getName(), pokemonData)
    return true, pokemonData
end

function calculateCaptureChance(ballKey, pokemonName, pokemonLevel, pokemonHP)
    local ballInfo = getBallInfo(ballKey)
    local baseRate = ballInfo.chanceMultiplier or 1.0
    local pokemonCatchRate = pokemonConfig.catchRates[pokemonName] or 45
    local hpFactor = (100 - pokemonHP) / 100
    local levelFactor = math.max(0.1, (50 - pokemonLevel) / 50)
    local catchRateFactor = pokemonCatchRate / 255
    local baseCaptureChance = 30
    local finalChance = math.min(95, baseCaptureChance * baseRate * (0.3 + hpFactor * 0.3 + levelFactor * 0.2 + catchRateFactor * 0.2))
    if ballKey == "masterball" then
        finalChance = 100
    end
    return math.floor(finalChance)
end

pokeball:onUse(function(player, item, fromPosition, target, toPosition, isHotkey)
    local tile = Tile(toPosition)
    if not tile then
        player:sendCancelMessage("You can only use this on creature corpses.")
        return false
    end
    if not tile:getTopDownItem() then
        player:sendCancelMessage("You can only use this on creature corpses.")
        return false
    end
    if not ItemType(tile:getTopDownItem():getId()):isCorpse() then
        player:sendCancelMessage("You can only use this on creature corpses.")
        return false
    end
    local corpse = tile:getTopDownItem()
    local owner = corpse:getAttribute(ITEM_ATTRIBUTE_CORPSEOWNER)
    if owner ~= 0 and owner ~= player:getId() then
        player:sendCancelMessage("You are not the owner of this corpse.")
        return false
    end
    local corpseId = corpse:getId()
    local corpuseName = corpse:getName()
    local pokemonLevel = tonumber(corpse:getCustomAttribute("OriginalLevel")) or math.random(5, 20)
    local pokemonHP = tonumber(corpse:getCustomAttribute("CurrentHealth")) or 0
    local pokemonName = pokemonConfig.corpseMapping[corpseId]
    if not pokemonName then
        player:sendCancelMessage("This creature cannot be captured.")
        return false
    end
    if player:getFreeCapacity() < ItemType(getBallInfo(getBallKey(item:getId())).usedOn):getWeight() then
        player:sendCancelMessage("You don't have enough capacity.")
        return false
    end
    local ballKey = getBallKey(item:getId())
    local ballInfo = getBallInfo(ballKey)
    item:remove(1)
    sendPokeballAnimation(fromPosition, toPosition, ballKey)
    local captureChance = calculateCaptureChance(ballKey, pokemonName, pokemonLevel, pokemonHP)
    local attempts = math.random(1, 3)
    player:sendTextMessage(MESSAGE_STATUS_CONSOLE_BLUE,
        string.format("You threw a %s at %s! (Capture chance: %d%%)",
        ballInfo.name, pokemonName, captureChance))
    sendCaptureAttemptAnimation(toPosition, attempts)
    local captureSuccess = math.random(1, 100) <= captureChance
    addEvent(function()
        if captureSuccess then
            local ivs = generateIVs()
            local nature = generateNature()
            local ability = generateAbility(pokemonName)
            local shiny = isShiny(pokemonName)
            corpse:remove()
            local success, pokemonData = doAddPokeball(player, pokemonName, pokemonLevel, ballKey, ivs, nature, ability, shiny)
            if success then
                addPokemonCapture(player:getName(), pokemonName, ballInfo.name, true)
                sendCaptureSuccessAnimation(toPosition, shiny)
                if shiny or pokemonData.perfection >= 95 then
                    local notifyMsg = string.format("%s caught a %s%s%s (level %d)!",
                        player:getName(),
                        pokemonName,
                        shiny and " ✨ (Shiny)" or "",
                        pokemonData.perfection >= 95 and " (Perfect IVs!)" or "",
                        pokemonLevel
                    )
                    notifyNearbyPlayers(toPosition, notifyMsg, shiny)
                end
                local shinyText = shiny and " ✨" or ""
                player:sendTextMessage(MESSAGE_EVENT_ADVANCE,
                    string.format("Congratulations! You caught %s%s (level %d)!", pokemonName, shinyText, pokemonLevel))
                local publicMsg = string.format("%s caught a %s%s (level %d)!",
                    player:getName(), pokemonName, shinyText, pokemonLevel)
                notifyNearbyPlayers(toPosition, publicMsg, shiny)
                local detailedMsg = string.format(
                    "%s captured! Level %d | Nature: %s | Ability: %s | IVs: %d/%d/%d/%d/%d/%d (%.1f%% perfect)",
                    pokemonName, pokemonLevel, nature, ability,
                    ivs.hp, ivs.attack, ivs.defense, ivs.specialAttack, ivs.specialDefense, ivs.speed,
                    pokemonData.perfection
                )
                player:sendTextMessage(MESSAGE_STATUS_CONSOLE_ORANGE, detailedMsg)
            else
                player:sendCancelMessage("Failed to create pokeball.")
            end
        else
            sendCaptureFailAnimation(toPosition)
            addPokemonCapture(player:getName(), pokemonName, ballInfo.name, false)
            player:sendTextMessage(MESSAGE_STATUS_CONSOLE_RED,
                string.format("%s broke free from the %s!", pokemonName, ballInfo.name))
            local emptyBall = player:addItem(ballInfo.emptyId, 1)
            if emptyBall then
                emptyBall:setAttribute(ITEM_ATTRIBUTE_DESCRIPTION,
                    string.format("This %s was used but failed to catch a Pokemon.", ballInfo.name))
            else
                player:addMoney(100)
                player:sendTextMessage(MESSAGE_STATUS_WARNING,
                    "Your pokeball was lost, but you received some compensation.")
            end
        end
    end, 2000)
    return true
end)

pokeball:id(11826)
pokeball:id(11832)
pokeball:id(11835)
pokeball:id(2389)
pokeball:register()

local pokeballRelease = Action()

pokeballRelease:onUse(function(player, item, fromPosition, target, toPosition, isHotkey)
    local pokemonName = item:getCustomAttribute("pokemonName")
    local pokemonLevel = item:getCustomAttribute("pokemonLevel")
    local pokemonGUID = item:getCustomAttribute("pokemonGUID")
    if not pokemonName then
        return false
    end
    return releaseOrReturnPokemon(player, item)
end)

pokeballRelease:id(11828)
pokeballRelease:id(11833)
pokeballRelease:id(11834)
pokeballRelease:id(11836)
pokeballRelease:id(11837)
pokeballRelease:id(2390)
pokeballRelease:id(2391)
pokeballRelease:register()
