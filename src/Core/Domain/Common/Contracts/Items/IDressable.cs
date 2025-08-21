using Domain.Common.Contracts.Creatures;

namespace Domain.Common.Contracts.Items;

public interface IDressable
{
    void DressedIn(IPlayer player);
    void UndressFrom(IPlayer player);
}