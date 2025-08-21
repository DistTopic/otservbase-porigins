using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PoriginsServer.Game.Core.Domain.Entities.MailBox;

/// <summary>
/// Represents a player's mailbox for receiving items
/// </summary>
[Table("mailboxes")]
public class MailBox
{
    [Key]
    [Column("id")]
    public int Id { get; set; }
    
    [Column("player_id")]
    public uint PlayerId { get; set; }
    
    [Column("max_items")]
    public int MaxItems { get; set; } = 1000;
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    public virtual ICollection<MailItem> Items { get; set; } = new List<MailItem>();
}
