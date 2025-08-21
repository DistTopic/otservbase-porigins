using System;
using Domain.Chat;
using Domain.Common.Contracts.Chats;
using PoriginsServer.Server.Events.Chat;

namespace PoriginsServer.Server.Events.Subscribers;

public class ChatChannelEventSubscriber : IChatChannelEventSubscriber
{
    private readonly ChatMessageAddedEventHandler chatMessageAddedEventHandler;

    public ChatChannelEventSubscriber(ChatMessageAddedEventHandler chatMessageAddedEventHandler)
    {
        this.chatMessageAddedEventHandler = chatMessageAddedEventHandler;
    }

    public void Subscribe(ChatChannel chatChannel)
    {
        chatChannel.OnMessageAdded += chatMessageAddedEventHandler.Execute;
    }

    public void Unsubscribe(ChatChannel chatChannel)
    {
        throw new NotImplementedException();
    }
}