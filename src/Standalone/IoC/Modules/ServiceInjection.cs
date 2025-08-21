using System.Reflection;
using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Domain.Combat.Attacks;
using Domain.Combat.Monster;
using Domain.Combat.Player;
using Domain.Combat.Validations;
using Domain.Common;
using Domain.Common.Contracts.Inspection;
using Domain.Common.Contracts.Services;
using Domain.Common.Contracts.World;
using Domain.Common.Configuration;
using Domain.Creatures.Services;
using Domain.Items.Services;
using Domain.Items.Services.ItemTransform;
using Domain.Party;
using Domain.SafeTrade;
using Domain.SafeTrade.Operations;
using Domain.Services;
using Domain.Spells;
using Domain.World.Services;
using PoriginsServer.Networking.EventHandlers.Creature;
using PoriginsServer.Server.Commands.Player.UseItem;
using PoriginsServer.Server.Services;

namespace Standalone.IoC.Modules;

/// <summary>
///     Contains the registration of various game services and operations for the dependency injection container.
/// </summary>
public static class ServiceInjection
{
    /// <summary>
    ///     Registers various game services and operations with the dependency injection container.
    /// </summary>
    /// <param name="builder">The container builder instance.</param>
    /// <param name="configuration">The configuration instance for settings.</param>
    /// <returns>The container builder instance with the registered services and operations.</returns>
    public static IServiceCollection AddServices(this IServiceCollection builder, IConfiguration configuration)
    {
        // Configure Discord settings
        builder.Configure<DiscordConfiguration>(discordConfig => 
            configuration.GetSection(DiscordConfiguration.SectionName).Bind(discordConfig));
        
        //Game services
        builder.AddSingleton<IDealTransaction, DealTransaction>();
        builder.AddSingleton<ICoinTransaction, CoinTransaction>();
        builder.AddSingleton<ISharedExperienceConfiguration, SharedExperienceConfiguration>();
        builder.AddSingleton<IPartyInviteService, PartyInviteService>();
        builder.AddSingleton<ISummonService, SummonService>();
        builder.AddSingleton<IToMapMovementService, ToMapMovementService>();
        builder.AddSingleton<IMapService, MapService>();
        builder.AddSingleton<IMapTool, MapTool>();
        builder.AddSingleton<IPlayerUseService, PlayerUseService>();
        builder.AddSingleton<IItemMovementService, ItemMovementService>();
        builder.AddSingleton<IItemService, ItemService>();
        builder.AddSingleton<IStaticToDynamicTileService, StaticToDynamicTileService>();
        builder.AddSingleton<SafeTradeSystem>();
        builder.AddSingleton<IItemRequirementService, ItemRequirementService>();
        builder.AddSingleton<IExperienceSharingService, ExperienceSharingService>();
        builder.AddSingleton<ICreatureDeathService, CreatureDeathService>();
        builder.AddSingleton<IPlayerSkullService, PlayerSkullService>();
        builder.AddSingleton<ILootService, LootService>();
        
        // Pokemon services
        builder.AddSingleton<IPokemonService, PokemonService>();
        builder.AddSingleton<IPokemonMoveService, PokemonMoveService>();
        
        // Discord service for notifications
        builder.AddSingleton<IDiscordService, DiscordService>();
        builder.AddSingleton<HttpClient>(); // Required for DiscordService
        
        // Chat and communication services
        builder.AddSingleton<PoriginsServer.Game.Core.Domain.Common.Contracts.Services.IChatChannelService, PoriginsServer.Game.Core.Domain.Services.ChatChannelService>();
        
        // Depot and Mail services
        builder.AddSingleton<PoriginsServer.Game.Core.Domain.Common.Contracts.Services.IMailBoxService, PoriginsServer.Game.Core.Domain.Services.MailBoxService>();
        builder.AddSingleton<PoriginsServer.Game.Core.Domain.Common.Contracts.Services.IDepotService, PoriginsServer.Game.Core.Domain.Services.DepotService>();
        builder.AddSingleton<PoriginsServer.Game.Core.Domain.Common.Contracts.Services.IStashService, PoriginsServer.Game.Core.Domain.Services.StashService>();
        
        // Register DbContext for Pokemon service (uses the existing NeoContext)
        builder.AddSingleton<Microsoft.EntityFrameworkCore.DbContext>(provider => 
            provider.GetRequiredService<PoriginsServer.Data.Contexts.NeoContext>());

        //Operations
        builder.AddSingleton<TradeItemExchanger>();

        //Items
        builder.AddSingleton<IDecayService, DecayService>();
        builder.AddSingleton<IItemTransformService, ItemTransformService>();
        builder.AddSingleton<IItemRemoveService, ItemRemoveService>();
        builder.AddSingleton<IItemAbilityApplierService, ItemAbilityApplierService>();
        builder.AddSingleton<ItemUseValidation>();

        builder.AddSingleton<MagicFieldService>();

        //game builders
        builder.RegisterAssemblyTypes<IInspectionTextBuilder>(Container.AssemblyCache);

        //application services
        builder.AddSingleton<HotkeyService>();
        builder.AddSingleton<PlayerLocationResolver>();

        builder.AddSingleton<IEventAggregator, EventAggregator>();

        Assembly.GetAssembly(typeof(PlayerConditionChangedEventHandler));
        builder.RegisterAssembliesByInterface(typeof(IApplicationEventHandler<>));

        builder.AddSingleton<IAttackService, AttackService>();
        builder.AddSingleton<AttackValidation>();
        builder.AddSingleton<SingleTargetAttackService>();
        builder.AddSingleton<AreaAttackService>();
        builder.AddSingleton<BloodPoolService>();
        builder.AddSingleton<ConditionAttackService>();

        builder.AddSingleton<MonsterCombatService>();
        builder.AddSingleton<PlayerCombatService>();

        //spells
        builder.AddSingleton<SpellService>();
        builder.AddSingleton<SpellCastValidation>();

        return builder;
    }
}