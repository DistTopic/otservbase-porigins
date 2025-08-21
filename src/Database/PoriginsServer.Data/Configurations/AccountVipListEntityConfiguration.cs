using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PoriginsServer.Data.Entities;

namespace PoriginsServer.Data.Configurations;

public class AccountVipListEntityConfiguration : IEntityTypeConfiguration<AccountVipListEntity>
{
    public void Configure(EntityTypeBuilder<AccountVipListEntity> builder)
    {
        builder.HasKey(e => new { e.AccountId, e.PlayerId });

        builder.Property(e => e.AccountId);
        builder.Property(e => e.PlayerId);
        builder.Property(e => e.Description).HasMaxLength(100);
        builder.Property(e => e.GroupId).HasDefaultValue(0);
        
        builder.HasIndex(e => e.GroupId).HasDatabaseName("IX_accounts_vip_list_group_id");
    }
}