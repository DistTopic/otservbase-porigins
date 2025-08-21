using Domain.Chat;
using Domain.Common.Contracts.Creatures;

namespace PoriginsServer.Server.Common.Contracts.Scripts.Services;

public interface ITalkActionScriptService
{
    bool Say(IPlayer player, SpeechType type, string text);
}