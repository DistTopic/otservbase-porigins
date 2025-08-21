using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PoriginsServer.Game.Core.Domain.Entities.Depot;

namespace PoriginsServer.Data.Configurations;

public class DepotChestEntityConfiguration : IEntityTypeConfiguration<DepotChest>
{
    public void Configure(EntityTypeBuilder<DepotChest> builder)
    {
        builder.ToTable("depot_chests");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(e => e.PlayerId)
            .HasColumnName("player_id")
            .IsRequired();

        builder.Property(e => e.DepotId)
            .HasColumnName("depot_id")
            .IsRequired();

        builder.Property(e => e.MaxItems)
            .HasColumnName("max_items")
            .IsRequired()
            .HasDefaultValue(2000);

        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(e => e.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(e => e.DepotLockerId)
            .HasColumnName("depot_locker_id")
            .IsRequired();

        // Relationships
        builder.HasMany(e => e.Items)
            .WithOne(e => e.DepotChest)
            .HasForeignKey(e => e.DepotChestId)
            .OnDelete(DeleteBehavior.Cascade);

        // DepotLocker relationship configured in DepotLockerEntityConfiguration

        // Indexes
        builder.HasIndex(e => e.PlayerId)
            .HasDatabaseName("idx_depot_chests_player_id");

        builder.HasIndex(e => e.DepotLockerId)
            .HasDatabaseName("idx_depot_chests_depot_locker_id");

        builder.HasIndex(e => new { e.PlayerId, e.DepotId })
            .HasDatabaseName("idx_depot_chests_player_depot");
    }
}
