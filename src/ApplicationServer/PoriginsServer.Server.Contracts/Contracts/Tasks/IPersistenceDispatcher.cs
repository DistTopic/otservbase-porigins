using System;
using System.Threading;
using System.Threading.Tasks;

namespace PoriginsServer.Server.Common.Contracts.Tasks;

public interface IPersistenceDispatcher : IDisposable
{
    void AddEvent(Func<Task> evt);
    void Start(CancellationToken token);
    Task WaitForCompletionAsync();
    void Shutdown();
}