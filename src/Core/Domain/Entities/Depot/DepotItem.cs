using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PoriginsServer.Game.Core.Domain.Entities.Depot;

[Table("depot_items")]
public class DepotItem
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid DepotChestId { get; set; }

    [Required]
    public ushort ItemId { get; set; }

    [Required]
    public uint Count { get; set; } = 1;

    [Required]
    public byte Slot { get; set; }

    public string? Attributes { get; set; } // JSON serialized item attributes

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey(nameof(DepotChestId))]
    public virtual DepotChest DepotChest { get; set; } = null!;
}
