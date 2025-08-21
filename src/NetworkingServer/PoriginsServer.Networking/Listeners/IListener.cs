using System.Threading;

namespace PoriginsServer.Networking.Listeners;

internal interface IListener
{
    void BeginListening(CancellationToken cancellationToken);
    void EndListening();
}