local playerTextEdit = CreatureEvent("PlayerTextEdit")

playerTextEdit:onTextEdit(function(player, item, text)
    logger.info('playerTextEdit.onTextEdit')
    return true
end)

playerTextEdit:register()
