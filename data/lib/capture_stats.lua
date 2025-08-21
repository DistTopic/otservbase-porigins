-- Sistema de contagem de capturas Pokemon
local captureStats = {}

-- Tabela global para armazenar estatísticas de captura
if not PokemonCaptureStats then
    PokemonCaptureStats = {}
end

-- Função para incrementar contador de captura
function addPokemonCapture(playerName, pokemonName, ballType, success)
    if not PokemonCaptureStats[playerName] then
        PokemonCaptureStats[playerName] = {
            totalAttempts = 0,
            totalCaptured = 0,
            pokemonCaptured = {},
            ballsUsed = {
                ["Poke Ball"] = 0,
                ["Great Ball"] = 0,
                ["Ultra Ball"] = 0,
                ["Master Ball"] = 0
            },
            ballsSuccessful = {
                ["Poke Ball"] = 0,
                ["Great Ball"] = 0,
                ["Ultra Ball"] = 0,
                ["Master Ball"] = 0
            }
        }
    end

    local stats = PokemonCaptureStats[playerName]
    
    -- Incrementar tentativas totais
    stats.totalAttempts = stats.totalAttempts + 1
    
    -- Incrementar uso da pokeball
    stats.ballsUsed[ballType] = (stats.ballsUsed[ballType] or 0) + 1
    
    if success then
        -- Incrementar capturas bem sucedidas
        stats.totalCaptured = stats.totalCaptured + 1
        stats.ballsSuccessful[ballType] = (stats.ballsSuccessful[ballType] or 0) + 1
        
        -- Incrementar contador específico do Pokemon
        if not stats.pokemonCaptured[pokemonName] then
            stats.pokemonCaptured[pokemonName] = 0
        end
        stats.pokemonCaptured[pokemonName] = stats.pokemonCaptured[pokemonName] + 1
    end
    
    print(string.format("CAPTURE_STATS: %s - Attempts: %d, Captured: %d, %s used: %d (success: %d)",
        playerName, stats.totalAttempts, stats.totalCaptured, ballType, 
        stats.ballsUsed[ballType], stats.ballsSuccessful[ballType]))
end

-- Função para obter estatísticas de um player
function getPokemonCaptureStats(playerName)
    return PokemonCaptureStats[playerName]
end

-- Função para obter taxa de sucesso
function getCaptureSuccessRate(playerName, ballType)
    local stats = PokemonCaptureStats[playerName]
    if not stats then
        return 0
    end
    
    local used = stats.ballsUsed[ballType] or 0
    local successful = stats.ballsSuccessful[ballType] or 0
    
    if used == 0 then
        return 0
    end
    
    return math.floor((successful / used) * 100)
end

-- Função para formatar estatísticas para exibição
function formatCaptureStats(playerName)
    local stats = PokemonCaptureStats[playerName]
    if not stats then
        return "No capture statistics found for " .. playerName
    end
    
    local message = string.format("=== Capture Statistics for %s ===\n", playerName)
    message = message .. string.format("Total Attempts: %d\n", stats.totalAttempts)
    message = message .. string.format("Total Captured: %d\n", stats.totalCaptured)
    
    if stats.totalAttempts > 0 then
        local overallRate = math.floor((stats.totalCaptured / stats.totalAttempts) * 100)
        message = message .. string.format("Overall Success Rate: %d%%\n", overallRate)
    end
    
    message = message .. "\n=== Pokeball Statistics ===\n"
    for ballType, used in pairs(stats.ballsUsed) do
        if used > 0 then
            local successful = stats.ballsSuccessful[ballType] or 0
            local rate = math.floor((successful / used) * 100)
            message = message .. string.format("%s: %d used, %d successful (%d%%)\n", 
                ballType, used, successful, rate)
        end
    end
    
    message = message .. "\n=== Pokemon Captured ===\n"
    for pokemonName, count in pairs(stats.pokemonCaptured) do
        message = message .. string.format("%s: %d\n", pokemonName, count)
    end
    
    return message
end

return captureStats
