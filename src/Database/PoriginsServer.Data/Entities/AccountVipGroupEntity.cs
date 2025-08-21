using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PoriginsServer.Data.Entities;

[Table("account_vip_groups")]
public class AccountVipGroupEntity
{
    [Key]
    [Column("id")]
    public int Id { get; set; }
    
    [Column("account_id")]
    public int AccountId { get; set; }
    
    [Column("group_id")]
    public byte GroupId { get; set; }
    
    [Column("group_name")]
    [StringLength(32)]
    public string GroupName { get; set; }
    
    [Column("icon_id")]
    public byte IconId { get; set; }
    
    [Column("customizable")]
    public bool Customizable { get; set; } = true;
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("AccountId")]
    public virtual AccountEntity Account { get; set; }
}
