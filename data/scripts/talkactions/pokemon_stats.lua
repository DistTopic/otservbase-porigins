local statsCommand = TalkAction("!pokestats", "!capturestats")

statsCommand:onSay(function(player, words, param)
    local targetName = param ~= "" and param or player:getName()

    if param ~= "" then
        local targetPlayer = Player(targetName)
        if not targetPlayer then
            player:sendCancelMessage("Player not found.")
            return false
        end
    end

    local captureStats = dofile(CORE_DIRECTORY .. "/lib/capture_stats.lua")
    local statsText = formatCaptureStats(targetName)
    
    player:showTextDialog(1234, statsText)
    
    return false
end)

statsCommand:register()