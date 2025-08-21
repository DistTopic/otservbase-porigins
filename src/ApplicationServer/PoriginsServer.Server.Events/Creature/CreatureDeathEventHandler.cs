using PoriginsServer.Data.Interfaces;
using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Services;
using Domain.Creatures.Events;
using Domain.Creatures.Monster.Summon;
using Domain.World.Map;
using PoriginsServer.Server.Common.Contracts;
using System;
using System.Linq;

namespace PoriginsServer.Server.Events.Creature;

public class CreatureDeathEventHandler(
    IPlayerRepository playerRepository,
    IPlayerDeathRepository playerDeathRepository,
    IGameCreatureManager creatureManager,
    ICreatureDeathService creatureDeathService,
    IExperienceSharingService experienceSharingService,
    ILootService lootService,
    GameConfiguration gameConfiguration)
    : IApplicationEventHandler<CreatureDeathEvent>
{
    public void Handle(CreatureDeathEvent @event)
    {
        var deadCreature = @event.DeadCreature;
        var by = @event.Attacker;
        //lua script can be added here to handle loot creation

        _ = lootService.CreateLootContainer(deadCreature, by);

        var damageRecordResult = deadCreature.ReceivedDamages.GetDamageRecords(gameConfiguration.Death);

        creatureDeathService.Handle(deadCreature, by, damageRecordResult.DamageRecords);

        experienceSharingService.Share(deadCreature);

        // bloodPoolService.CreateSplash(deadCreature);

        switch (deadCreature)
        {
            case IMonster monster:
                OnMonsterKilled(monster);
                break;
            case IPlayer player:
                // Recall todos os Pokemon summons quando o player morrer
                RecallPokemonOnPlayerDeath(player);
                
                player.MoveToTemple();
                playerRepository.SavePlayer(player);
                playerDeathRepository.Save(player, damageRecordResult);
                break;
        }
    }

    private void OnMonsterKilled(ICombatActor creature)
    {
        if (creature is Summon summon)
        {
            creatureManager.RemoveCreature(summon);
            return;
        }

        if (creature is not IMonster monster) return;
        creatureManager.AddKilledMonsters(monster);
    }

    private void RecallPokemonOnPlayerDeath(IPlayer player)
    {
        try
        {
            // Criar uma cópia da lista de summons para evitar modificação durante iteração
            var summonsToRecall = player.Summons.ToList();
            
            foreach (var summon in summonsToRecall)
            {
                try
                {
                    // Use injected GameCreatureManager to ensure proper cleanup and NotifyCreatureDisappeared
                    creatureManager.RemoveCreature(summon);
                }
                catch (Exception ex)
                {
                    
                    // Tentar remoção forçada se o método normal falhar
                    try
                    {
                        player.Summons.Remove(summon);
                    }
                    catch (Exception ex2)
                    {
                    }
                }
            }
            
            // Verificação final e cleanup forçado se necessário
            if (player.Summons.Count > 0)
            {
                try
                {
                    player.Summons.Clear();
                }
                catch (Exception ex)
                {
                }
            }
        }
        catch (Exception ex)
        {
        }
    }
}