local onlineRecordTrigger = CreatureEvent("OnlineRecordTrigger")

onlineRecordTrigger:onLogin(function(player)
    addEvent(function()
        if _G.checkOnlineRecord then
            _G.checkOnlineRecord()
        end
    end, 1000)
    
    return true
end)

onlineRecordTrigger:onLogout(function(player)
    addEvent(function()
        if _G.checkOnlineRecord then
            _G.checkOnlineRecord()
        end
    end, 1000)
    
    return true
end)

onlineRecordTrigger:register()