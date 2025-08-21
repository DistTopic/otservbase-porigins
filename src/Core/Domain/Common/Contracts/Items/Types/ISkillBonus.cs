using Domain.Common.Contracts.Creatures;

namespace Domain.Common.Contracts.Items.Types;

public interface ISkillBonus
{
    void AddSkillBonus(IPlayer player);
    void RemoveSkillBonus(IPlayer player);
}