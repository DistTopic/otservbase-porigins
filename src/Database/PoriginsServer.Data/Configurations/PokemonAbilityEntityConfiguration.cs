using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Database;

namespace PoriginsServer.Data.Configurations;

public class PokemonAbilityEntityConfiguration : IEntityTypeConfiguration<PokemonAbilityEntity>
{
    public void Configure(EntityTypeBuilder<PokemonAbilityEntity> builder)
    {
        builder.ToTable("pokemon_abilities");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Id)
            .HasColumnName("id")
            .HasMaxLength(36)
            .IsRequired();
            
        builder.Property(e => e.Name)
            .HasColumnName("name")
            .HasMaxLength(50)
            .IsRequired();
            
        builder.Property(e => e.Description)
            .HasColumnName("description");
            
        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();
            
        builder.Property(e => e.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        // Unique constraint on name
        builder.HasIndex(e => e.Name)
            .IsUnique();
    }
}

public class PokemonSpeciesAbilityEntityConfiguration : IEntityTypeConfiguration<PokemonSpeciesAbilityEntity>
{
    public void Configure(EntityTypeBuilder<PokemonSpeciesAbilityEntity> builder)
    {
        builder.ToTable("pokemon_species_abilities");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();
            
        builder.Property(e => e.PokemonSpeciesId)
            .HasColumnName("pokemon_species_id")
            .IsRequired();
            
        builder.Property(e => e.AbilityId)
            .HasColumnName("ability_id")
            .HasMaxLength(36)
            .IsRequired();
            
        builder.Property(e => e.SlotNumber)
            .HasColumnName("slot_number")
            .IsRequired();
            
        builder.Property(e => e.ProbabilityPercentage)
            .HasColumnName("probability_percentage")
            .HasColumnType("decimal(5,2)")
            .IsRequired();

        // Index on pokemon_species_id for better query performance
        builder.HasIndex(e => e.PokemonSpeciesId);
        
        // Index on ability_id for better query performance
        builder.HasIndex(e => e.AbilityId);
        
        // Unique constraint on species_id + slot_number
        builder.HasIndex(e => new { e.PokemonSpeciesId, e.SlotNumber })
            .IsUnique();
    }
}
