using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Location.Structs;

namespace PoriginsServer.Server.Common.Contracts.Scripts.Services;

public interface IActionScriptService
{
    bool HasAction(IItem item);
    bool UseItem(IPlayer player, Location pos, byte stackpos, byte index, IItem item, IThing target = null);

    bool UseItem(IPlayer player, Location fromPos, Location toPos, byte toStackPos, IItem item, IThing target = null,
        bool isHotkey = false);
}