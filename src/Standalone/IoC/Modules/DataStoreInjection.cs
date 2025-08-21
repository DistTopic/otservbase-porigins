using Microsoft.Extensions.DependencyInjection;
using PoriginsServer.Data.InMemory.DataStores;
using Domain.Common.Contracts.DataStores;

namespace Standalone.IoC.Modules;

public static class DataStoreInjection
{
    public static IServiceCollection AddDataStores(this IServiceCollection builder)
    {
        builder.AddSingleton<IItemTypeStore, ItemTypeStore>();

        builder.AddSingleton<IChatChannelStore, ChatChannelStore>();

        builder.AddSingleton<IGuildStore, GuildStore>();

        builder.AddSingleton<INpcTypeStore, NpcTypeStore>();

        builder.AddSingleton<IMonsterTypeStore, MonsterTypeStore>();

        builder.AddSingleton<IVocationStore, VocationStore>();

        builder.AddSingleton<ICoinTypeStore, CoinTypeStore>();

        builder.AddSingleton<IAreaEffectStore, AreaEffectStore>();

        builder.AddSingleton<IPlayerOutFitStore, PlayerOutFitStore>();

        builder.AddSingleton<IQuestDataStore, QuestDataDataStore>();

        builder.AddSingleton<IItemClientServerIdMapStore, ItemClientServerIdMapStore>();

        builder.AddSingleton<IGroupStore, GroupStore>();

        return builder;
    }
}