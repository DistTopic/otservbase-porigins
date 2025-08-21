using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.World;
using Domain.Common.Helpers;
using Domain.Common.Location;
using Domain.Creatures.Player.Inventory;
using Domain.SafeTrade;
using PoriginsServer.Networking.Packets.Incoming.Trade;
using PoriginsServer.Server.Common.Contracts;
using PoriginsServer.Server.Common.Contracts.Commands;

namespace PoriginsServer.Server.Commands.Trade;

public class TradeRequestCommand : ICommand
{
    private readonly IGameCreatureManager _creatureManager;
    private readonly IMap _map;
    private readonly SafeTradeSystem _tradeSystem;

    public TradeRequestCommand(SafeTradeSystem tradeSystem, IGameCreatureManager creatureManager, IMap map)
    {
        _tradeSystem = tradeSystem;
        _creatureManager = creatureManager;
        _map = map;
    }

    public void RequestTrade(IPlayer player, TradeRequestPacket packet)
    {
        if (Guard.AnyNull(player, packet)) return;

        var item = GetItem(player, packet);
        if (item is null) return;

        _creatureManager.TryGetPlayer(packet.PlayerId, out var secondPlayer);
        if (secondPlayer is null) return;

        _tradeSystem.Request(player, secondPlayer, item);
    }

    private IItem GetItem(IPlayer player, TradeRequestPacket packet)
    {
        if (packet.Location.Type == LocationType.Ground)
        {
            if (_map[packet.Location] is not { } tile) return null;
            return tile.TopDownItemOnStack;
        }

        if (packet.Location.Slot == Slot.Backpack)
        {
            var item = player.Inventory[Slot.Backpack];
            item?.SetNewLocation(packet.Location);
            return item;
        }

        if (packet.Location.Type == LocationType.Container)
        {
            var item = player.Containers[packet.Location.ContainerId][packet.Location.ContainerSlot];
            item?.SetNewLocation(packet.Location);
            return item;
        }

        if (packet.Location.Type == LocationType.Slot)
        {
            var item = player.Inventory[packet.Location.Slot];
            item?.SetNewLocation(packet.Location);
            return item;
        }

        return null;
    }
}