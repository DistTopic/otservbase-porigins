using Microsoft.Extensions.DependencyInjection;
using PoriginsServer.Networking.Handlers.ClientVersion;
using PoriginsServer.Networking.Listeners;
using PoriginsServer.Networking.Protocols;

namespace Standalone.IoC.Modules;

public static class NetworkInjection
{
    public static IServiceCollection AddNetwork(this IServiceCollection builder)
    {
        builder.AddSingleton<LoginProtocol>();
        builder.AddSingleton<GameProtocol>();
        builder.AddSingleton<LoginListener>();
        builder.AddSingleton<GameListener>();
        builder.AddSingleton<ClientProtocolVersion>();
        return builder;
    }
}