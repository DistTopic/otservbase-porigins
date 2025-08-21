using Domain.Chat;
using Domain.Common.Contracts.Creatures;

namespace PoriginsServer.Scripts.LuaJIT.Interfaces;

public interface ITalkAction
{
    bool ExecuteSay(IPlayer player, string words, string param, SpeechType type);
}