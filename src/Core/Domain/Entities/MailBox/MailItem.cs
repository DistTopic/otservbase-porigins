using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PoriginsServer.Game.Core.Domain.Entities.MailBox;

/// <summary>
/// Represents an item stored in a player's mailbox
/// </summary>
[Table("mail_items")]
public class MailItem
{
    [Key]
    [Column("id")]
    public int Id { get; set; }
    
    [Column("mailbox_id")]
    public int MailBoxId { get; set; }
    
    [Column("player_id")]
    public uint PlayerId { get; set; }
    
    [Column("item_id")]
    public ushort ItemId { get; set; }
    
    [Column("amount")]
    public byte Amount { get; set; }
    
    [Column("attributes")]
    public string? Attributes { get; set; }
    
    [Column("sender_name")]
    public string? SenderName { get; set; }
    
    [Column("message")]
    public string? Message { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    public virtual MailBox MailBox { get; set; } = null!;
}
