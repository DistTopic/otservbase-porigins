using System;
using System.Linq;
using Domain.Chat;
using Domain.Common.Contracts;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.World;
using Domain.Common.Contracts.World.Tiles;

namespace Domain.Creatures.Events.Player;

public class PlayerLoggedInEventHandler : IGameEventHandler
{
    private readonly IChatChannelStore _chatChannelStore;
    private readonly IMap _map;

    public PlayerLoggedInEventHandler(IChatChannelStore chatChannelStore, IMap map)
    {
        _chatChannelStore = chatChannelStore;
        _map = map;
    }

    public void Execute(IPlayer player)
    {
        if (player is null) return;

        // Check if player is already on the map to prevent duplication
        var currentTile = _map[player.Location];
        var playerAlreadyOnMap = false;

        // Check using IDynamicTile.HasCreature or TopCreatureOnStack
        if (currentTile is IDynamicTile dynamicTile)
            playerAlreadyOnMap = dynamicTile.HasCreature && dynamicTile.TopCreatureOnStack?.CreatureId == player.CreatureId;
        else if (currentTile != null)
            playerAlreadyOnMap = currentTile.TopCreatureOnStack?.CreatureId == player.CreatureId;
        
        if (!playerAlreadyOnMap)
            _map.PlaceCreature(player);

        if (player.Guild != null)
            player.Guild.AddMember(player);

        JoinChannels(player);
    }

    private void JoinChannels(IPlayer player)
    {
        var channels = _chatChannelStore.All.Where(x => x.Opened);

        channels = player.Channels.PersonalChannels is null
            ? channels
            : channels.Concat(player.Channels.PersonalChannels?.Where(x => x.Opened) ?? Array.Empty<ChatChannel>());

        channels = player.Channels.PrivateChannels is not { } privateChannels
            ? channels
            : channels.Concat(privateChannels.Where(x => x.Opened));

        foreach (var channel in channels) player.Channels.JoinChannel(channel);
    }
}