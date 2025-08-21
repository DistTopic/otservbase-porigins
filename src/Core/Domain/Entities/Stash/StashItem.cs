using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PoriginsServer.Game.Core.Domain.Entities.Stash;

/// <summary>
/// Represents an item stored in a player's stash
/// </summary>
[Table("stash_items")]
public class StashItem
{
    [Key]
    [Column("id")]
    public int Id { get; set; }
    
    [Column("player_id")]
    public uint PlayerId { get; set; }
    
    [Column("item_id")]
    public ushort ItemId { get; set; }
    
    [Column("amount")]
    public byte Amount { get; set; }
    
    [Column("attributes")]
    public string? Attributes { get; set; }
    
    [Column("slot_position")]
    public int SlotPosition { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Constants for stash system
    public const uint MAX_STASH_ITEMS = 5000;
    public const uint MAX_DIFFERENT_ITEMS = 1000;
}
