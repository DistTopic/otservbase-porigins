using Domain.Common.Contracts;
using Domain.Common.Contracts.Creatures;
using PoriginsServer.Scripts.LuaJIT.Events.Creatures;
using PoriginsServer.Scripts.LuaJIT.Events.Npcs;
using PoriginsServer.Scripts.LuaJIT.Events.Players;

namespace PoriginsServer.Scripts.LuaJIT.Events;

public class CreatureEventsSubscriber(
    CreatureOnThinkEventHandler creatureOnThinkEventHandler,
    CreatureOnPrepareDeathEventHandler creatureOnPrepareDeathEventHandler,
    PlayerOnLoginEventHandler playerOnLoginEventHandler,
    PlayerOnLogoutEventHandler playerOnLogoutEventHandler,
    PlayerOnAdvanceEventHandler playerOnAdvanceEventHandler,
    PlayerOnTextEditEventHandler playerOnTextEditEventHandler,
    CreatureOnAppearEventHandler creatureOnAppearEventHandler,
    CreatureOnDisappearEventHandler creatureOnDisappearEventHandler,
    CreatureOnMoveEventHandler creatureOnMoveEventHandler,
    NpcOnHearEventHandler npcOnDeEquipEventHandler,
    NpcOnPlayerCloseChannelEventHandler npcOnPlayerCloseChannelEventHandler,
    NpcOnSellItemEventHandler npcOnSellItemEventHandler,
    NpcOnBuyItemEventHandler npcOnBuyItemEventHandler) : ICreatureEventSubscriber, IGameEventSubscriber
{
    public void Subscribe(ICreature creature)
    {
        creature.OnThink += creatureOnThinkEventHandler.Execute;

        if (creature is ICombatActor actor) actor.OnBeforeDeath += creatureOnPrepareDeathEventHandler.Execute;

        if (creature is IPlayer player)
        {
            player.OnLoggedIn += playerOnLoginEventHandler.Execute;
            player.OnLoggedOut += playerOnLogoutEventHandler.Execute;
            player.OnLevelAdvanced += playerOnAdvanceEventHandler.Execute;
            player.OnWroteText += playerOnTextEditEventHandler.Execute;
        }

        if (creature is INpc npc)
        {
            npc.OnAppear += creatureOnAppearEventHandler.Execute;
            npc.OnDisappear += creatureOnDisappearEventHandler.Execute;
            npc.OnCreatureMove += creatureOnMoveEventHandler.Execute;

            npc.OnHear += npcOnDeEquipEventHandler.Execute;
            npc.OnPlayerCloseChannel += npcOnPlayerCloseChannelEventHandler.Execute;
        }

        if (creature is IShopperNpc npcShopper)
        {
            npcShopper.OnSellItem += npcOnSellItemEventHandler.Execute;
            npcShopper.OnBuyItem += npcOnBuyItemEventHandler.Execute;
        }
    }

    public void Unsubscribe(ICreature creature)
    {
        creature.OnThink -= creatureOnThinkEventHandler.Execute;

        if (creature is ICombatActor actor) actor.OnBeforeDeath -= creatureOnPrepareDeathEventHandler.Execute;

        if (creature is IPlayer player)
        {
            player.OnLoggedIn -= playerOnLoginEventHandler.Execute;
            player.OnLoggedOut -= playerOnLogoutEventHandler.Execute;
            player.OnLevelAdvanced -= playerOnAdvanceEventHandler.Execute;
            player.OnWroteText -= playerOnTextEditEventHandler.Execute;
        }

        if (creature is INpc npc)
        {
            npc.OnAppear -= creatureOnAppearEventHandler.Execute;
            npc.OnDisappear -= creatureOnDisappearEventHandler.Execute;
            npc.OnCreatureMove -= creatureOnMoveEventHandler.Execute;

            npc.OnHear -= npcOnDeEquipEventHandler.Execute;
            npc.OnPlayerCloseChannel -= npcOnPlayerCloseChannelEventHandler.Execute;
        }

        if (creature is IShopperNpc npcShopper)
        {
            npcShopper.OnSellItem -= npcOnSellItemEventHandler.Execute;
            npcShopper.OnBuyItem -= npcOnBuyItemEventHandler.Execute;
        }
    }
}