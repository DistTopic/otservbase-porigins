using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using PoriginsServer.Data.Entities;
using PoriginsServer.Data.Interfaces;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.World;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using Serilog;

namespace PoriginsServer.Server.Managers;

/// <summary>
///     Control creatures on game
/// </summary>
public class GameCreatureManager : IGameCreatureManager
{
    private readonly ICreatureGameInstance _creatureInstances;
    private readonly ILogger _logger;
    private readonly IMap _map;

    private readonly ConcurrentDictionary<uint, IConnection> _playersConnection;
    private readonly IWorldRecordRepository _worldRecordRepository;

    public GameCreatureManager(
        ICreatureGameInstance creatureInstances,
        IMap map,
        ILogger logger,
        IWorldRecordRepository worldRecordRepository)
    {
        _creatureInstances = creatureInstances;
        _map = map;
        _playersConnection = new ConcurrentDictionary<uint, IConnection>();
        _logger = logger;
        _worldRecordRepository = worldRecordRepository;
    }

    /// <summary>
    ///     Gets all creatures in game
    /// </summary>
    /// <returns></returns>
    public IEnumerable<ICreature> GetCreatures()
    {
        return _creatureInstances.All();
    }

    /// <summary>
    ///     Adds killed monsters
    /// </summary>
    /// <param name="monster"></param>
    public void AddKilledMonsters(IMonster monster)
    {
        _creatureInstances.TryRemove(monster.CreatureId);
        _creatureInstances.AddKilledMonsters(monster);
    }

    /// <summary>
    ///     Gets creature instance on game
    /// </summary>
    /// <param name="id">Creature Id</param>
    /// <param name="player"></param>
    /// <returns></returns>
    public bool TryGetPlayer(uint id, out IPlayer player)
    {
        player = default;
        if (TryGetCreature(id, out var creature) && creature is IPlayer)
        {
            player = (IPlayer)creature;
            return true;
        }

        return false;
    }

    public virtual bool TryGetPlayer(string name, out IPlayer player)
    {
        player = default;

        if (string.IsNullOrWhiteSpace(name)) return false;

        var creature = _creatureInstances.All().FirstOrDefault(x =>
            x is IPlayer playerFound &&
            playerFound.Name.Trim().Equals(name.Trim(), StringComparison.InvariantCultureIgnoreCase));

        if (creature is not IPlayer p) return false;

        player = p;
        return true;
    }

    public bool IsPlayerLogged(IPlayer player)
    {
        return _creatureInstances.TryGetPlayer(player.Id, out player);
    }

    public bool TryGetLoggedPlayer(uint playerId, out IPlayer player)
    {
        var result = _creatureInstances.TryGetPlayer(playerId, out player);
        
        if (result && player != null)
            return true;
        
        return false;
    }

    public IEnumerable<IPlayer> GetAllLoggedPlayers()
    {
        return _creatureInstances.AllLoggedPlayers();
    }

    /// <summary>
    ///     Returns a creature by id
    /// </summary>
    /// <param name="id"></param>
    /// <param name="creature"></param>
    /// <returns></returns>
    public bool TryGetCreature(uint id, out ICreature creature)
    {
        return _creatureInstances.TryGetCreature(id, out creature);
    }

    /// <summary>
    ///     Removes creature from game
    ///     This method also removes creature from map
    /// </summary>
    /// <param name="creature"></param>
    /// <returns></returns>
    public bool RemoveCreature(ICreature creature)
    {
        // CRITICAL: Notify all creatures that this creature is being removed (Pokedashpota pattern)
        // This ensures that any creature attacking this one will stop attacking and clear their target
        NotifyCreatureDisappeared(creature);
        
        if (creature is IWalkableCreature walkableCreature) 
        {
            _map.RemoveCreature(walkableCreature);
        }

        _creatureInstances.TryRemove(creature.CreatureId);

        if (creature is ISummon summon)
            summon.Dismiss();
        else if (creature is IPlayer player)
        {
            // Create a copy of the summons list to avoid modification during iteration
            var summonsToRemove = player.Summons.ToList();
            
            foreach (var summonPlayer in summonsToRemove)
            {
                summonPlayer.Dismiss();
                _map.RemoveCreature(summonPlayer);
                _creatureInstances.TryRemove(summonPlayer.CreatureId);
            }
            
            // Clear the summons list to prevent any remaining references
            player.Summons.Clear();
        }

        return true;
    }

    /// <summary>
    ///     Adds player to game
    ///     This methods also adds player to map and to connection pool
    /// </summary>
    /// <param name="player"></param>
    /// <param name="connection"></param>
    /// <returns></returns>
    public IPlayer AddPlayer(IPlayer player, IConnection connection)
    {
        var playerIsLogged = _creatureInstances.TryGetPlayer(player.Id, out var playerLogged);
        player = playerLogged ?? player;

        connection.SetConnectionOwner(player);

        _playersConnection.AddOrUpdate(player.CreatureId, connection, (_, _) => connection);

        if (playerIsLogged) return player;

        AddCreature(player);
        _creatureInstances.AddPlayer(player);

        return player;
    }

    /// <summary>
    ///     Removes player from game, map and connection pool
    /// </summary>
    /// <param name="player"></param>
    /// <returns></returns>
    public bool RemovePlayer(IPlayer player)
    {
        if (_playersConnection.TryRemove(player.CreatureId, out var connection))
            connection.Disconnect();
        _creatureInstances.TryRemoveFromLoggedPlayers(player.Id);

        RemoveCreature(player);

        _logger.Information("{Player} was removed from game", player.Name);

        return true;
    }

    /// <summary>
    ///     Gets the player connection
    /// </summary>
    /// <param name="playerId"></param>
    /// <param name="connection"></param>
    /// <returns></returns>
    public virtual bool GetPlayerConnection(uint playerId, out IConnection connection)
    {
        return _playersConnection.TryGetValue(playerId, out connection);
    }

    public async Task<(bool, int, int)> CheckPlayersRecord(int worldId)
    {
        var actualCount = _creatureInstances.AllLoggedPlayers().Count();
        var lastWorldRecord = await _worldRecordRepository.GetLastFromWord(worldId);

        if (lastWorldRecord is null || actualCount > lastWorldRecord.Record)
        {
            await _worldRecordRepository.Insert(new WorldRecordEntity
            {
                CreatedAt = DateTime.UtcNow,
                Record = actualCount,
                WorldId = worldId
            });

            return (true, actualCount, lastWorldRecord is null ? 0 : lastWorldRecord.Record);
        }

        return (false, 0, 0);
    }

    /// <summary>
    ///     Adds creature to game and to map
    /// </summary>
    /// <param name="creature"></param>
    /// <returns></returns>
    private bool AddCreature(ICreature creature)
    {
        _creatureInstances.Add(creature);
        return true;
    }

    /// <summary>
    ///     Returns all killed monsters
    /// </summary>
    /// <returns></returns>
    public IImmutableList<Tuple<IMonster, TimeSpan>> GetKilledMonsters()
    {
        return _creatureInstances.AllKilledMonsters();
    }
    
    /// <summary>
    /// Notifies all creatures in the game that a specific creature has disappeared
    /// This ensures that any creature targeting the disappeared one will stop attacking
    /// Following the Pokedashpota pattern: onCreatureDisappear -> setAttackedCreature(nullptr)
    /// </summary>
    /// <param name="disappearedCreature">The creature that disappeared/was removed</param>
    private void NotifyCreatureDisappeared(ICreature disappearedCreature)
    {
        var allCreatures = _creatureInstances.All().ToList();
        var affectedCount = 0;
        
        foreach (var creature in allCreatures)
        {
            if (creature is ICombatActor combatActor)
            {
                // Check if this creature was attacking the one that disappeared
                if (combatActor.CurrentTarget?.CreatureId == disappearedCreature.CreatureId)
                {
                    combatActor.StopAttack(force: true);
                    affectedCount++;
                }
                // ADDITIONAL CHECK: Validate that current target still exists in the game
                else if (combatActor.CurrentTarget != null)
                {
                    // Check if target still exists in creature instances
                    bool targetExists = _creatureInstances.All().Any(c => c.CreatureId == combatActor.CurrentTarget.CreatureId);
                    
                    if (!targetExists)
                    {
                        combatActor.StopAttack(force: true);
                        affectedCount++;
                    }
                    else if (combatActor.CurrentTarget.CreatureId != disappearedCreature.CreatureId)
                    {
                    }
                }
                
                // Additional check: Also clear if creature is following or has the target but target doesn't exist anymore
                if (combatActor.IsFollowing && combatActor.Following?.CreatureId == disappearedCreature.CreatureId)
                {
                    combatActor.StopFollowing();
                    affectedCount++;
                }
                
                // Also check summons of this creature (like Pokedashpota does)
                if (creature.Summons?.Any() == true)
                {
                    foreach (var summon in creature.Summons.ToList())
                    {
                        if (summon is ICombatActor summonCombat && summon.CurrentTarget?.CreatureId == disappearedCreature.CreatureId)
                        {
                            summonCombat.StopAttack(force: true);
                            affectedCount++;
                        }
                        
                        if (summon is ICombatActor summonCombat2 && summon.IsFollowing && summon.Following?.CreatureId == disappearedCreature.CreatureId)
                        {
                            summonCombat2.StopFollowing();
                            affectedCount++;
                        }
                    }
                }
            }
        }
    }
}