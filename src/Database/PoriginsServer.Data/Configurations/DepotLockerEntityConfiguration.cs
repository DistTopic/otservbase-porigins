using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PoriginsServer.Game.Core.Domain.Entities.Depot;

namespace PoriginsServer.Data.Configurations;

public class DepotLockerEntityConfiguration : IEntityTypeConfiguration<DepotLocker>
{
    public void Configure(EntityTypeBuilder<DepotLocker> builder)
    {
        builder.ToTable("depot_lockers");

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

        builder.Property(e => e.IsMainDepot)
            .HasColumnName("is_main_depot")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(e => e.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Relationships
        builder.HasMany(e => e.Chests)
            .WithOne(e => e.DepotLocker)
            .HasForeignKey(e => e.DepotLockerId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-one relationship with MailBox (DepotLocker is the principal)
        builder.HasOne(e => e.MailBox)
            .WithOne(e => e.DepotLocker)
            .HasForeignKey<MailBox>(e => e.DepotLockerId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes
        builder.HasIndex(e => e.PlayerId)
            .HasDatabaseName("idx_depot_lockers_player_id");

        builder.HasIndex(e => new { e.PlayerId, e.DepotId })
            .IsUnique()
            .HasDatabaseName("uq_depot_lockers_player_depot");
    }
}
