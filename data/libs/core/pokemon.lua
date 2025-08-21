balls = {
    pokeball = {
        emptyId = 11826, 
        usedOn = 11828, 
        usedOff = 11828, 
        effectFail = CONST_ME_POFF, 
        effectSucceed = CONST_ME_MAGIC_GREEN, 
        missile = CONST_ANI_ENERGY, 
        effectRelease = CONST_ME_MAGIC_GREEN, 
        chanceMultiplier = 1.0,
        name = "Poke Ball"
    },
    greatball = {
        emptyId = 11832, 
        usedOn = 11833, 
        usedOff = 11834, 
        effectFail = CONST_ME_POFF, 
        effectSucceed = CONST_ME_MAGIC_BLUE, 
        missile = CONST_ANI_ENERGY, 
        effectRelease = CONST_ME_MAGIC_BLUE, 
        chanceMultiplier = 1.2,
        name = "Great Ball"
    },
    ultraball = {
        emptyId = 11835, 
        usedOn = 11836, 
        usedOff = 11837, 
        effectFail = CONST_ME_POFF, 
        effectSucceed = CONST_ME_MAGIC_RED, 
        missile = CONST_ANI_ENERGY, 
        effectRelease = CONST_ME_MAGIC_RED, 
        chanceMultiplier = 1.4,
        name = "Ultra Ball"
    },
    masterball = {
        emptyId = 2389, 
        usedOn = 2390, 
        usedOff = 2391, 
        effectFail = CONST_ME_POFF, 
        effectSucceed = CONST_ME_FIREWORK_BLUE, 
        missile = CONST_ANI_ENERGY, 
        effectRelease = CONST_ME_FIREWORK_BLUE, 
        chanceMultiplier = 100.0,
        name = "Master Ball"
    }
}

function getBallKey(itemId)
    for key, ballData in pairs(balls) do
        if itemId == ballData.emptyId or itemId == ballData.usedOn or itemId == ballData.usedOff then
            return key
        end
    end
    return "pokeball"
end

function getBallInfo(ballKey)
    return balls[ballKey] or balls["pokeball"]
end

function Item:isPokeball()
    local ballKey = getBallKey(self:getId())
    return ballKey ~= nil
end

function Item:getSpecialAttribute(attrName)
    if attrName == "pokeName" then
        return self:getCustomAttribute("pokemonName")
    elseif attrName == "pokeLevel" then
        return tonumber(self:getCustomAttribute("pokemonLevel")) or 1
    elseif attrName == "pokeBoost" then
        return 0
    elseif attrName == "pokeHealth" then
        return tonumber(self:getCustomAttribute("pokemonHealth")) or 100
    elseif attrName == "isBeingUsed" then
        return tonumber(self:getCustomAttribute("isActive")) or 0
    else
        return self:getCustomAttribute(attrName)
    end
end

function Item:setSpecialAttribute(attrName, value)
    if attrName == "pokeName" then
        self:setCustomAttribute("pokemonName", value)
    elseif attrName == "pokeLevel" then
        self:setCustomAttribute("pokemonLevel", value)
    elseif attrName == "pokeBoost" then
        -- não usado
    elseif attrName == "pokeHealth" then
        self:setCustomAttribute("pokemonHealth", value)
    elseif attrName == "isBeingUsed" then
        self:setCustomAttribute("isActive", value)
    else
        self:setCustomAttribute(attrName, value)
    end
end

function Item:getSummonLevel()
    return tonumber(self:getCustomAttribute("pokemonLevel")) or 1
end

function Item:getSummonBoost()
    return 0
end

function Item:getSummonOwner()
    return self:getCustomAttribute("owner") or ""
end

function Player:getUsingBall()
    local container = self:getSlotItem(CONST_SLOT_BACKPACK)
    if container then
        for i = 0, container:getSize() - 1 do
            local item = container:getItem(i)
            if item and item:isPokeball() and item:getSpecialAttribute("isBeingUsed") == 1 then
                return item
            end
        end
    end
    return nil
end

function Player:canReleaseSummon(level, boost, owner)
    return self:getLevel() >= level
end

function Player:isSummonBlocked()
    return false
end