using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items.Types.Usable;
using Domain.Common.Contracts.Items.Types;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.DataStores;
using Domain.Common.Contracts.Infrastructure;
using Domain.Common.Item;
using Domain.Common.Location.Structs;
using Domain.Items.Bases;
using Domain.Common.Enums;
using Domain.Chat;
using System;
using System.Collections.Concurrent;

namespace Domain.Items.Items.UsableItems;

public class EmptyPokeballItem : BaseItem, IUsableOnCreature, IUsableOnItem
{
    private static readonly ConcurrentDictionary<uint, DateTime> _playerCooldowns = new();
    private static readonly TimeSpan CooldownDuration = TimeSpan.FromSeconds(2);

    public EmptyPokeballItem(IItemType type, Location location) : base(type, location)
    {
    }

    public bool CanUseOn(ICreature onCreature)
    {
        
        // Can be used on any creature that contains "Bulbasaur" in the name
        return onCreature != null && onCreature.Name.Contains("Bulbasaur");
    }

    public void Use(IPlayer usedBy, ICreature usedOn)
    {
        
        // Check cooldown
        if (_playerCooldowns.TryGetValue(usedBy.CreatureId, out var lastUse) && 
            DateTime.UtcNow - lastUse < CooldownDuration)
        {
            usedBy.Say("You are still exhausted.", SpeechType.MonsterSay);
            return;
        }

        // Check if target is valid
        if (!CanUseOn(usedOn))
        {
            usedBy.Say("You can only capture Bulbasaur with this!", SpeechType.MonsterSay);
            return;
        }

        // Perform capture - the Lua system will handle the transformation
        PerformCapture(usedBy, usedOn.Name);
    }

    public bool CanUseOn(IItem onItem)
    {
        
        // Check if it's the fainted bulbasaur corpse (ID 2945) or any corpse with "fainted" in name
        if (onItem.Metadata.ServerId == 2945 || onItem.Metadata.Name.ToLower().Contains("fainted"))
        {
            return true;
        }
        
        return false;
    }

    public bool CanUseOn(ushort[] items, IItem onItem)
    {
        
        // Default implementation - just call the main CanUseOn method
        return CanUseOn(onItem);
    }

    public bool Use(ICreature usedBy, IItem onItem)
    {
        if (usedBy is not IPlayer player)
        {
            return false;
        }

        
        // Check cooldown
        if (_playerCooldowns.TryGetValue(player.CreatureId, out var lastUse) && 
            DateTime.UtcNow - lastUse < CooldownDuration)
        {
            player.Say("You are still exhausted.", SpeechType.MonsterSay);
            return false;
        }

        // Check if it's a corpse and contains a Pokemon
        if (!CanUseOn(onItem))
        {
            player.Say("You can only capture Pokemon from corpses.", SpeechType.MonsterSay);
            return false;
        }

        // Determine Pokemon name from corpse
        string pokemonName = "Bulbasaur"; // Default for fainted bulbasaur
        if (onItem.Metadata.ServerId == 2945)
        {
            pokemonName = "Fainted Bulbasaur";
        }
        
        // Perform capture - the Lua system will handle the transformation
        return PerformCapture(player, pokemonName);
    }

    private bool PerformCapture(IPlayer player, string pokemonName)
    {
        try
        {
            // Update cooldown
            _playerCooldowns[player.CreatureId] = DateTime.UtcNow;
            
            // Success message
            player.Say($"Gotcha! {pokemonName} was caught!", SpeechType.MonsterSay);
            
            // Store Pokemon data in the Master Ball's attributes
            // The Lua system will read these attributes and transform the item
            this.Attributes.SetCustomAttribute("CapturedCreature", pokemonName);
            this.Attributes.SetCustomAttribute("pokeName", pokemonName);
            this.Attributes.SetCustomAttribute("pokeLevel", "15"); // Default level for corpse
            this.Attributes.SetCustomAttribute("owner", player.Name);
            this.Attributes.SetCustomAttribute("captureTime", DateTime.UtcNow.ToString());
            this.Attributes.SetCustomAttribute("capturedFrom", "corpse");
            this.Attributes.SetCustomAttribute("captured", "true"); // Flag for Lua system
            
            
            return true;
        }
        catch (Exception ex)
        {
            player.Say("Something went wrong during capture!", SpeechType.MonsterSay);
            return false;
        }
    }

    public static bool IsApplicable(IItemType type)
    {
        return type.ServerId == 2389; // Empty Master Ball
    }
}
