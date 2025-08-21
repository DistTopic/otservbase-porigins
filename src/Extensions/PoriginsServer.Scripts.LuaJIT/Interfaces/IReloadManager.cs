using Domain.Common;

namespace PoriginsServer.Scripts.LuaJIT.Interfaces;

public interface IReloadManager
{
    bool Reload(ReloadType reloadType);
}