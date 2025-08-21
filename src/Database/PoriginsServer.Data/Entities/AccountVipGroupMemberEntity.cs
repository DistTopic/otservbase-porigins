using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PoriginsServer.Data.Entities;

[Table("account_vip_group_members")]
public class AccountVipGroupMemberEntity
{
    [Key]
    [Column("id")]
    public int Id { get; set; }
    
    [Column("account_id")]
    public int AccountId { get; set; }
    
    [Column("group_id")]
    public byte GroupId { get; set; }
    
    [Column("vip_player_id")]
    public int VipPlayerId { get; set; }
    
    [Column("added_at")]
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("AccountId")]
    public virtual AccountEntity Account { get; set; }
    
    [ForeignKey("VipPlayerId")]
    public virtual PlayerEntity VipPlayer { get; set; }
}
