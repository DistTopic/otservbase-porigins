local serverShutdown = GlobalEvent("ServerShutdown")
serverShutdown:onShutdown(function()
    logger.info('Server shutdown initiated - saving data and cleaning up')
    -- Aqui podem ser adicionadas rotinas de limpeza e salvamento
    return true
end)

-- onShutdown só executa uma vez no encerramento, interval obrigatório mas não usado
serverShutdown:interval(86400000) -- 24 horas para não interferir
serverShutdown:register()