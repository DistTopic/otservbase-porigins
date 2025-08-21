---@type TalkAction
local talkAction = TalkAction("/s")

talkAction:onSay(function(player, words, param)
    if not player:getGroup():getAccess() then
        return true
    end

    local position = player:getPosition()
    local monster = Game.createMonster(param, position)
    if monster then
        monster:setMaster(player)
        position:sendMagicEffect(CONST_ME_MAGIC_RED)
    else
        player:sendCancelMessage("There is not enough room.")
        position:sendMagicEffect(CONST_ME_POFF)
    end
    return true
end)

talkAction:separator(" ")
talkAction:register()
