local stash = Action()

stash:onUse(function(player, item, fromPosition, target, toPosition, isHotkey)
	player:openStash()
	return true
end)

stash:id(14403) -- POrigins stash ID
stash:register()
