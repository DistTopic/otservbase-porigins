local market = Action()

market:onUse(function(player, item, fromPosition, target, toPosition, isHotkey)
	player:openMarket()
	return true
end)

market:id(14405) -- POrigins market ID
market:register()
