local teleportToTown = TalkAction("/town")

teleportToTown:onSay(function(player, words, param)
    if param == "" then
        player:sendCancelMessage("Command param required.")
        return true
    end

    local town = Town(param) or Town(tonumber(param))
    if town then
        player:teleportTo(town:getTemplePosition())
    else
        player:sendCancelMessage("Town not found.")
    end
    return true
end)

teleportToTown:separator(" ")
teleportToTown:register()