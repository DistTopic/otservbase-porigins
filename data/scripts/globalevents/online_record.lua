local onlineRecord = GlobalEvent("online_record")

onlineRecord:onRecord(function(current, old)
    if current > old then
        Game.broadcastMessage("New record of online players: " .. current .. "!", MESSAGE_EVENT_ADVANCE)
    end
end)

onlineRecord:type("record")
onlineRecord:interval(86400000)
onlineRecord:register()