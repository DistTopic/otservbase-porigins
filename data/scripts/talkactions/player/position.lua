---@type TalkAction
local talkAction = TalkAction("!position")

---@param player Player
---@param words string
---@param param string
talkAction:onSay(function(player, words, param)
    local position = player:getPosition()
    player:sendTextMessage(MESSAGE_STATUS_CONSOLE_BLUE, "Your current position is: " .. position.x .. ", " .. position.y .. ", " .. position.z .. ".")
    return true
end)

talkAction:register()
