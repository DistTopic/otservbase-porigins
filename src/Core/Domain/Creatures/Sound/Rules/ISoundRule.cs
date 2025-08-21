using Domain.Chat;
using Domain.Common.Contracts.Creatures;

namespace Domain.Creatures.Sound.Rules;

internal interface ISoundRule
{
    bool IsApplicable(SpeechType type);
    bool IsSatisfied(ICreature creature, SpeechType type, ICreature spectator);
}