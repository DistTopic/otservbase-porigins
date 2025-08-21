local serverSave = GlobalEvent("ServerSave")
serverSave:onThink(function()
    return true
end)

serverSave:interval(3600000)
serverSave:register()