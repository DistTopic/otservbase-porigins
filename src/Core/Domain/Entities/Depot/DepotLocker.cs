using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PoriginsServer.Game.Core.Domain.Entities.Depot;

[Table("depot_lockers")]
public class DepotLocker
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public uint PlayerId { get; set; }

    [Required]
    public ushort DepotId { get; set; }

    [Required]
    public bool IsMainDepot { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual ICollection<DepotChest> Chests { get; set; } = new List<DepotChest>();
    public virtual MailBox? MailBox { get; set; }

    // Constants for depot system
    public const ushort MAIN_DEPOT_ID = 100;
    public const uint MAX_DEPOT_ITEMS = 2000;
    public const byte DEFAULT_CHEST_COUNT = 17; // Standard Tibia depot chest count
}
