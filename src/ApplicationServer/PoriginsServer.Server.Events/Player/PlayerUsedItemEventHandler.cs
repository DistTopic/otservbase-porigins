using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types.Usable;
using Domain.Common.Creatures;
using PoriginsServer.Networking.Packets.Outgoing.Effect;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Events.Player;

public class PlayerUsedItemEventHandler
{
    private readonly IGameServer game;

    public PlayerUsedItemEventHandler(IGameServer game)
    {
        this.game = game;
    }

    public void Execute(IPlayer player, IThing onThing, IUsableOn item)
    {
        if (item.Effect == EffectT.None) return;

        foreach (var spectator in game.Map.GetPlayersAtPositionZone(onThing.Location))
        {
            if (!game.CreatureManager.GetPlayerConnection(spectator.CreatureId, out var connection)) continue;

            connection.OutgoingPackets.Enqueue(new MagicEffectPacket(onThing.Location, item.Effect));
            connection.Send();
        }
    }
}