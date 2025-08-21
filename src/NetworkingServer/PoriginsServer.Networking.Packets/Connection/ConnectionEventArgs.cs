using System;
using PoriginsServer.Server.Common.Contracts.Network;

namespace PoriginsServer.Networking.Packets.Connection;

public class ConnectionEventArgs : EventArgs, IConnectionEventArgs
{
    public ConnectionEventArgs(Connection connection)
    {
        Connection = connection;
    }

    public IConnection Connection { get; }
}