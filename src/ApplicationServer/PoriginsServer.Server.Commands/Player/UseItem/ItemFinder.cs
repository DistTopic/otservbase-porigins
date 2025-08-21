using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Location;
using Domain.Common.Location.Structs;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Commands.Player.UseItem;

public class ItemFinderService
{
    private readonly IGameServer _gameServer;
    private readonly HotkeyService _hotkeyService;

    public ItemFinderService(HotkeyService hotkeyService, IGameServer gameServer)
    {
        _hotkeyService = hotkeyService;
        _gameServer = gameServer;
    }

    public IItem Find(IPlayer player, Location itemLocation, ushort clientId)
    {
        if (itemLocation.IsHotkey) return _hotkeyService.GetItem(player, clientId);

        var itemFound = itemLocation switch
        {
            _ when itemLocation.Type == LocationType.Ground => _gameServer.Map[itemLocation] is not { } tile
                ? null
                : tile.TopDownItemOnStack,
            _ when itemLocation.Type == LocationType.Slot => player.Inventory[itemLocation.Slot],
            _ when itemLocation.Type == LocationType.Container => player.Containers[itemLocation.ContainerId][
                itemLocation.ContainerSlot],
            _ => null
        };

        itemFound?.SetNewLocation(itemLocation, true);
        return itemFound;
    }
}