using Domain.Common.Contracts;
using Domain.Common.Contracts.Creatures;
using Domain.Creatures.Monster.Loot;
using Domain.Creatures.Monster.Summon;
using PoriginsServer.Extensions.Chat;
using PoriginsServer.Server.Services;

namespace PoriginsServer.Extensions.Events.Creatures;

public class CreatureDroppedLootEventHandler : IGameEventHandler
{
    public void Execute(ICombatActor deadCreature, Loot loot)
    {
        if (deadCreature is Summon) return;
        if (loot?.Owners is null) return;

        foreach (var owner in loot.Owners)
        {
            if (owner is not IPlayer player) continue;

            if (player.Channels.PersonalChannels is null) continue;

            var lootContentText = deadCreature?.Corpse?.ToString() ?? "nothing";

            var lootText = $"Loot of a {deadCreature?.Name.ToLower()}: {lootContentText}.";

            SendToLootChannel(player, lootText);
            NotificationSenderService.Send(player, lootText);
        }
    }

    private static void SendToLootChannel(IPlayer player, string lootText)
    {
        foreach (var channel in player.Channels.PersonalChannels)
        {
            if (channel is not LootChannel lootChannel) continue;

            lootChannel.WriteMessage(lootText,
                out _);
        }
    }
}