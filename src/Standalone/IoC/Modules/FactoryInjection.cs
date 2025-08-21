using Microsoft.Extensions.DependencyInjection;
using Domain.Chat.Factory;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.World.Tiles;
using Domain.Creatures.Factories;
using Domain.Items.Factories;
using Domain.Items.Factories.AttributeFactory;
using Domain.World.Factories;
using PoriginsServer.Networking.Handlers;

namespace Standalone.IoC.Modules;

public static class FactoryInjection
{
    public static IServiceCollection AddFactories(this IServiceCollection builder)
    {
        builder.AddSingleton<IItemFactory, ItemFactory>();
        builder.AddSingleton<DefenseEquipmentFactory>();
        builder.AddSingleton<WeaponFactory>();
        builder.AddSingleton<ContainerFactory>();
        builder.AddSingleton<GroundFactory>();
        builder.AddSingleton<RuneFactory>();
        builder.AddSingleton<CumulativeFactory>();
        builder.AddSingleton<GenericItemFactory>();

        builder.AddSingleton<ProtectionFactory>();
        builder.AddSingleton<DecayableFactory>();
        builder.AddSingleton<SkillBonusFactory>();
        builder.AddSingleton<ChargeableFactory>();

        builder.AddSingleton<ChatChannelFactory>();

        builder.AddSingleton<ILiquidPoolFactory, LiquidPoolFactory>();
        builder.AddSingleton<ICreatureFactory, CreatureFactory>();
        builder.AddSingleton<IMonsterFactory, MonsterFactory>();
        builder.AddSingleton<INpcFactory, NpcFactory>();
        builder.AddSingleton<ITileFactory, TileFactory>();
        builder.AddSingleton<PacketHandlerRouter>();

        return builder;
    }
}