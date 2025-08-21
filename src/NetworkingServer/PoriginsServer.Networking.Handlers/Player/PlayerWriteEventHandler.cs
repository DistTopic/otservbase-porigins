using PoriginsServer.Data.InMemory.DataStores;
using Domain.Common.Contracts.Items.Types;
using PoriginsServer.Networking.Packets.Incoming;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;
using PoriginsServer.Server.Tasks;

namespace PoriginsServer.Networking.Handlers.Player;

public class PlayerWriteEventHandler : PacketHandler
{
    private readonly IGameServer _game;

    public PlayerWriteEventHandler(IGameServer game)
    {
        _game = game;
    }

    public override void HandleMessage(IReadOnlyNetworkMessage message, IConnection connection)
    {
        var writeTextPacket = new WriteTextPacket(message);

        if (!_game.CreatureManager.TryGetPlayer(connection.CreatureId, out var player)) return;

        if (!ItemTextWindowStore.Get(player, writeTextPacket.WindowTextId, out var item)) return;

        if (item is not IReadable readable) return;

        _game.Dispatcher.AddEvent(new Event(() =>
            player.Write(readable, writeTextPacket.Text)));
    }
}