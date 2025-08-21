local playerLogout = CreatureEvent("PlayerLogout")

playerLogout:onLogout(function(player)
    logger.info('playerLogout.onLogout')

    -- Events
    player:unregisterEvent("ExtendedOpcode")
    player:unregisterEvent("PlayerDeath")
    player:unregisterEvent("PlayerAdvance")
    player:unregisterEvent("PlayerPrepareDeath")
    player:unregisterEvent("PlayerTextEdit")
    player:unregisterEvent("PlayerKill")
    player:unregisterEvent("PlayerManaChange")
    player:unregisterEvent("PlayerHealthChange")

    return true
end)

playerLogout:register()
