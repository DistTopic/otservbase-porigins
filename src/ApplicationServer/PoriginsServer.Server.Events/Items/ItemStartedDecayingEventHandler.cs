using Domain.Common.Contracts.Items;
using PoriginsServer.Server.Common.Contracts;

namespace PoriginsServer.Server.Events.Items;

public class ItemStartedDecayingEventHandler
{
    private readonly IDecayableItemManager _decayableItemManager;

    public ItemStartedDecayingEventHandler(IDecayableItemManager decayableItemManager)
    {
        _decayableItemManager = decayableItemManager;
    }

    public void Execute(IItem item)
    {
        _decayableItemManager.Add(item);
    }
}