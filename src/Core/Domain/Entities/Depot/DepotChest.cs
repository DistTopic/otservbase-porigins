using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PoriginsServer.Game.Core.Domain.Entities.Depot;

[Table("depot_chests")]
public class DepotChest
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public uint PlayerId { get; set; }

    [Required]
    public ushort DepotId { get; set; }

    [Required]
    public uint MaxItems { get; set; } = 2000;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Foreign key for DepotLocker relationship
    public Guid DepotLockerId { get; set; }

    // Navigation properties
    public virtual ICollection<DepotItem> Items { get; set; } = new List<DepotItem>();
    public virtual DepotLocker DepotLocker { get; set; } = null!;

    // Helper methods
    public bool IsFull => Items.Count >= MaxItems;
    
    public bool CanAddItem(int quantity = 1)
    {
        return Items.Count + quantity <= MaxItems;
    }
}
