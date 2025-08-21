if not Game.getPlayerCount then
    function Game.getPlayerCount()
        local players = Game.getPlayers()
        return players and #players or 0
    end
end

if not Game.getCreatureCount then
    function Game.getCreatureCount()
        local playerCount = Game.getPlayerCount()
        local monsterCount = Game.getMonsterCount and Game.getMonsterCount() or 0
        local npcCount = Game.getNpcCount and Game.getNpcCount() or 0
        return playerCount + monsterCount + npcCount
    end
end