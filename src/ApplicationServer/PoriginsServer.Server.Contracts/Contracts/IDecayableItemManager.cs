using Domain.Common.Contracts.Items;

namespace PoriginsServer.Server.Common.Contracts;

public interface IDecayableItemManager
{
    void Add(IItem item);
    void DecayExpiredItems();
}