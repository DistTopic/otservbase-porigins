if not monsterCustomAttributes then
    monsterCustomAttributes = {}
end

function Monster:setCustomAttribute(key, value)
    if not self or not key then
        return false
    end
    
    local monsterId = self:getId()
    if not monsterId then
        return false
    end
    
    if not monsterCustomAttributes[monsterId] then
        monsterCustomAttributes[monsterId] = {}
    end
    
    monsterCustomAttributes[monsterId][key] = value
    return true
end

function Monster:getCustomAttribute(key)
    if not self or not key then
        return nil
    end
    
    local monsterId = self:getId()
    if not monsterId or not monsterCustomAttributes[monsterId] then
        return nil
    end
    
    local value = monsterCustomAttributes[monsterId][key]
    return value
end

function Monster:removeCustomAttribute(key)
    if not self or not key then
        return false
    end
    
    local monsterId = self:getId()
    if not monsterId or not monsterCustomAttributes[monsterId] then
        return false
    end
    
    monsterCustomAttributes[monsterId][key] = nil
    return true
end

function Monster:cleanupCustomAttributes()
    local monsterId = self:getId()
    if monsterId and monsterCustomAttributes[monsterId] then
        monsterCustomAttributes[monsterId] = nil
    end
end

function Monster:setTarget(target)
    return true
end

function Monster:setFollowCreature(creature)
    return true
end

function Monster:setDropLoot(dropLoot)
    return true
end

function Monster:setMaster(master)
    return true
end

function Monster:getMaster()
    return nil
end

function Creature:addSummon(monster)
    local summon = Monster(monster)
    if not summon then
        return false
    end
    summon:setTarget(nil)
    summon:setFollowCreature(nil)
    summon:setDropLoot(false)
    summon:setMaster(self)
    return true
end

function Creature:removeSummon(monster)
    local summon = Monster(monster)
    if not summon then
        return false
    end

    summon:setTarget(nil)
    summon:setFollowCreature(nil)
    summon:setDropLoot(true)
    summon:setMaster(nil)
    return true
end

function hasSummons(creature)
    if not creature then return false end
    local summons = creature:getSummons()
    if summons and #summons > 0 then
        return true
    end
    return false
end

function Monster:getPokemonLevel()
    local level = self:getCustomAttribute("pokemonLevel")
    if level then
        return tonumber(level) or 1
    end
    return 1
end
