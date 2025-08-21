using Domain.Common.Contracts.Creatures;
using Domain.Common.Creatures;
using Domain.Common.Helpers;
using PoriginsServer.Networking.Packets.Outgoing.Player;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Server.Events.Player;

public abstract class PlayerLevelChangeEventHandler
{
    private readonly IGameServer game;

    protected PlayerLevelChangeEventHandler(IGameServer game)
    {
        this.game = game;
    }

    public void Execute(IPlayer player, SkillType skillType, int fromLevel, int toLevel)
    {
        if (Guard.IsNull(player)) return;

        if (!game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection)) return;

        SendLevelChangeMessage(skillType, connection, fromLevel, toLevel);

        connection.OutgoingPackets.Enqueue(new PlayerStatusPacket(player));

        connection.Send();
    }

    protected abstract void SendLevelChangeMessage(SkillType skillType, IConnection connection, int fromLevel,
        int toLevel);
}