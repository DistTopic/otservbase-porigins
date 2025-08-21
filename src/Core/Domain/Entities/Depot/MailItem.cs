using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PoriginsServer.Game.Core.Domain.Entities.Depot;

[Table("mail_items")]
public class MailItem
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid MailBoxId { get; set; }

    [Required]
    public ushort ItemId { get; set; }

    [Required]
    public uint Count { get; set; } = 1;

    [Required]
    public byte Slot { get; set; }

    public string? Attributes { get; set; } // JSON serialized item attributes

    [MaxLength(500)]
    public string? Message { get; set; } // Mail message (for Pokemon capture notifications)

    [MaxLength(100)]
    public string? Sender { get; set; } = "System";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; } = false;

    // Navigation properties
    [ForeignKey(nameof(MailBoxId))]
    public virtual MailBox MailBox { get; set; } = null!;
}
