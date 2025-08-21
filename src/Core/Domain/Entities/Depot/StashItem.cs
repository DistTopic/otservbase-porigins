using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PoriginsServer.Game.Core.Domain.Entities.Depot;

[Table("stash_items")]
public class StashItem
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public uint PlayerId { get; set; }

    [Required]
    public ushort ItemId { get; set; }

    [Required]
    public uint Count { get; set; } = 1;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Constants for stash system
    public const uint MAX_STASH_ITEMS = 10000; // Per item type
    public const uint MAX_DIFFERENT_ITEMS = 5000; // Different item types in stash
}
