local playerAdvance = CreatureEvent("PlayerAdvance")

playerAdvance:onAdvance(function(player, skill, killer, oldValue, newValue)
    logger.info('playerAdvance.onAdvance')
    return true
end)

playerAdvance:register()
