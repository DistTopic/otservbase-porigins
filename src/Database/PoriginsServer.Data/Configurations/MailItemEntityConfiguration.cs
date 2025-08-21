using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PoriginsServer.Game.Core.Domain.Entities.Depot;

namespace PoriginsServer.Data.Configurations;

public class MailItemEntityConfiguration : IEntityTypeConfiguration<MailItem>
{
    public void Configure(EntityTypeBuilder<MailItem> builder)
    {
        builder.ToTable("mail_items");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(e => e.MailBoxId)
            .HasColumnName("mailbox_id")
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

        builder.Property(e => e.Message)
            .HasColumnName("message")
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(e => e.Sender)
            .HasColumnName("sender")
            .HasMaxLength(100)
            .HasDefaultValue("System");

        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(e => e.IsRead)
            .HasColumnName("is_read")
            .HasDefaultValue(false);

        // Relationships configured via attributes in entity

        // Indexes
        builder.HasIndex(e => e.MailBoxId)
            .HasDatabaseName("idx_mail_items_mailbox_id");

        builder.HasIndex(e => e.ItemId)
            .HasDatabaseName("idx_mail_items_item_id");

        builder.HasIndex(e => new { e.MailBoxId, e.Slot })
            .IsUnique()
            .HasDatabaseName("uq_mail_items_mailbox_slot");

        builder.HasIndex(e => e.IsRead)
            .HasDatabaseName("idx_mail_items_is_read");
    }
}
