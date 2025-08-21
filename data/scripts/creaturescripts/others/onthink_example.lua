local onthinkExample = CreatureEvent("onthinkExample")

onthinkExample:onThink(function(creature, interval)
    logger.info('onthinkExample.onThink2')
    return true
end)

onthinkExample:register()
