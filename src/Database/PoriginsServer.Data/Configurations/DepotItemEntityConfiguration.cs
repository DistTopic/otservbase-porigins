using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PoriginsServer.Game.Core.Domain.Entities.Depot;

namespace PoriginsServer.Data.Configurations;

public class DepotItemEntityConfiguration : IEntityTypeConfiguration<DepotItem>
{
    public void Configure(EntityTypeBuilder<DepotItem> builder)
    {
        builder.ToTable("depot_items");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(e => e.DepotChestId)
            .HasColumnName("depot_chest_id")
            .IsRequired();

        builder.Property(e => e.ItemId)
            .HasColumnName("item_id")
            .IsRequired();

        builder.Property(e => e.Count)
            .HasColumnName("count")
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(e => e.Slot)
            .HasColumnName("slot")
            .IsRequired();

        builder.Property(e => e.Attributes)
            .HasColumnName("attributes")
            .HasColumnType("text")
            .IsRequired(false);

        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Relationships configured via attributes in entity

        // Indexes
        builder.HasIndex(e => e.DepotChestId)
            .HasDatabaseName("idx_depot_items_depot_chest_id");

        builder.HasIndex(e => e.ItemId)
            .HasDatabaseName("idx_depot_items_item_id");

        builder.HasIndex(e => new { e.DepotChestId, e.Slot })
            .IsUnique()
            .HasDatabaseName("uq_depot_items_chest_slot");
    }
}
