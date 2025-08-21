using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Common.Helpers;
using PoriginsServer.Server.Attributes;

namespace PoriginsServer.Loaders;

public static class ScriptSearch
{
    public static IEnumerable<Type> All => GameAssemblyCache.Cache
        .Where(type => type.IsDefined(typeof(ExtensionAttribute), false));

    public static Type Get(string name)
    {
        var type = All.FirstOrDefault(x => x.Name.Equals(name));
        return type;
    }
}