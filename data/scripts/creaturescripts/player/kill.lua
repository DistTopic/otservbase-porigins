local playerKill = CreatureEvent("PlayerKill")

playerKill:onKill(function(player, target, lastHit)
    logger.info('playerKill.onKill')
    return true
end)

playerKill:register()
