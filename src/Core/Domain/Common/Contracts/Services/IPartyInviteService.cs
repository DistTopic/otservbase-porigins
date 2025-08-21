using Domain.Common.Contracts.Creatures;

namespace Domain.Common.Contracts.Services;

public interface IPartyInviteService
{
    void Invite(IPlayer player, IPlayer invited);
}