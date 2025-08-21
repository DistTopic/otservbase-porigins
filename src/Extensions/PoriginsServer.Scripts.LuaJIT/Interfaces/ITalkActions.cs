using Domain.Chat;
using Domain.Common.Contracts.Creatures;
using PoriginsServer.Scripts.LuaJIT.Enums;

namespace PoriginsServer.Scripts.LuaJIT.Interfaces;

public interface ITalkActions
{
    public bool CheckWord(IPlayer player, SpeechType type, string words, string word, TalkAction talkActionPtr);

    public TalkActionResultType CheckPlayerCanSayTalkAction(IPlayer player, SpeechType type, string words);

    public bool RegisterLuaEvent(TalkAction talkAction);

    public void Clear();

    public TalkAction GetTalkAction(string word);
}