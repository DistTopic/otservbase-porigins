local playerPrepareDeath = CreatureEvent("PlayerPrepareDeath")

playerPrepareDeath:onPrepareDeath(function(player, killer, realDamage)
    logger.info('playerPrepareDeath.onPrepareDeath')
    return true
end)

playerPrepareDeath:register()
