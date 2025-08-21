local serverStartup = GlobalEvent("ServerStartup")
serverStartup:onStartup(function()
    logger.info('Server startup completed successfully')
    -- Aqui podem ser adicionadas inicializações específicas do servidor
    return true
end)

-- onStartup só executa uma vez na inicialização, interval obrigatório mas não usado
serverStartup:interval(86400000) -- 24 horas para não interferir
serverStartup:register()