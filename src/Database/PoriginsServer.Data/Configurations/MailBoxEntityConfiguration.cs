using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PoriginsServer.Game.Core.Domain.Entities.Depot;

namespace PoriginsServer.Data.Configurations;

public class MailBoxEntityConfiguration : IEntityTypeConfiguration<MailBox>
{
    public void Configure(EntityTypeBuilder<MailBox> builder)
    {
        builder.ToTable("mailboxes");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(e => e.PlayerId)
            .HasColumnName("player_id")
            .IsRequired();

        builder.Property(e => e.MaxItems)
            .HasColumnName("max_items")
            .IsRequired()
            .HasDefaultValue(100);

        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(e => e.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Add foreign key property for DepotLocker
        builder.Property<Guid?>("DepotLockerId")
            .HasColumnName("depot_locker_id")
            .IsRequired(false);

        // Relationships
        builder.HasMany(e => e.Items)
            .WithOne(e => e.MailBox)
            .HasForeignKey(e => e.MailBoxId)
            .OnDelete(DeleteBehavior.Cascade);

        // DepotLocker relationship configured in DepotLockerEntityConfiguration

        // Indexes
        builder.HasIndex(e => e.PlayerId)
            .IsUnique()
            .HasDatabaseName("uq_mailboxes_player_id");

        builder.HasIndex("DepotLockerId")
            .HasDatabaseName("idx_mailboxes_depot_locker_id");
    }
}
