---@type Action
local knife = Action()

knife:onUse(function(player, item, fromPosition, target, toPosition, isHotkey)
    return onUseKitchenKnife(player, item, fromPosition, target, toPosition, isHotkey)
end)

knife:id(2566)
knife:register()
