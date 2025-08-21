---@type Action
local machete = Action()

machete:onUse(function(player, item, fromPosition, target, toPosition, isHotkey)
    return true
end)

machete:id(2420, 2442)
machete:register()
