using Domain.Common.Contracts.Items;

namespace Domain.Common.Contracts;

public interface IFactory
{
    public event CreateItem OnItemCreated;
}