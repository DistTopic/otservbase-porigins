using Domain.Common.Contracts.Creatures;
using Domain.Common.Creatures;
using Domain.Common.Helpers;
using PoriginsServer.Networking.Packets.Outgoing.Player;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Events.Player;

public class PlayerUpdatedSkillPointsEventHandler
{
    private readonly IGameServer game;

    public PlayerUpdatedSkillPointsEventHandler(IGameServer game)
    {
        this.game = game;
    }

    public void Execute(IPlayer player, SkillType skill)
    {
        if (Guard.AnyNull(player)) return;
        if (!game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection)) return;

        connection.OutgoingPackets.Enqueue(new PlayerSkillsPacket(player));
        connection.Send();
    }

    public void Execute(IPlayer player, SkillType skill, sbyte increased)
    {
        if (game.CreatureManager.GetPlayerConnection(player.CreatureId, out var connection))
        {
            connection.OutgoingPackets.Enqueue(new PlayerSkillsPacket(player));
            connection.Send();
        }
    }
}