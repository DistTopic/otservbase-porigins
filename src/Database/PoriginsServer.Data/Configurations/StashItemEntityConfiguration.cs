using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PoriginsServer.Game.Core.Domain.Entities.Depot;

namespace PoriginsServer.Data.Configurations;

public class StashItemEntityConfiguration : IEntityTypeConfiguration<StashItem>
{
    public void Configure(EntityTypeBuilder<StashItem> builder)
    {
        builder.ToTable("stash_items");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(e => e.PlayerId)
            .HasColumnName("player_id")
            .IsRequired();

        builder.Property(e => e.ItemId)
            .HasColumnName("item_id")
            .IsRequired();

        builder.Property(e => e.Count)
            .HasColumnName("count")
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(e => e.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Indexes
        builder.HasIndex(e => e.PlayerId)
            .HasDatabaseName("idx_stash_items_player_id");

        builder.HasIndex(e => e.ItemId)
            .HasDatabaseName("idx_stash_items_item_id");

        builder.HasIndex(e => new { e.PlayerId, e.ItemId })
            .IsUnique()
            .HasDatabaseName("uq_stash_items_player_item");
    }
}
