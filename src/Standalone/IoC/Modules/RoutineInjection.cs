using Microsoft.Extensions.DependencyInjection;
using PoriginsServer.Server.Routines;

namespace Standalone.IoC.Modules;

public static class RoutineInjection
{
    public static IServiceCollection AddRoutines(this IServiceCollection builder)
    {
        return builder.RegisterAssembliesByInterface(typeof(IRoutine));
    }
}