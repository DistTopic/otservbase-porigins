using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Database;

namespace PoriginsServer.Data.Configurations;

public class PokemonSpeciesEntityConfiguration : IEntityTypeConfiguration<PokemonSpeciesEntity>
{
    public void Configure(EntityTypeBuilder<PokemonSpeciesEntity> builder)
    {
        builder.ToTable("pokemon_species");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();
            
        builder.Property(e => e.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();
            
        builder.Property(e => e.PokedexNumber)
            .HasColumnName("pokedex_number")
            .IsRequired();
            
        builder.Property(e => e.Type1)
            .HasColumnName("type_1")
            .HasMaxLength(20)
            .IsRequired();
            
        builder.Property(e => e.Type2)
            .HasColumnName("type_2")
            .HasMaxLength(20);
            
        builder.Property(e => e.BaseHp)
            .HasColumnName("base_hp")
            .IsRequired();
            
        builder.Property(e => e.BaseAttack)
            .HasColumnName("base_attack")
            .IsRequired();
            
        builder.Property(e => e.BaseDefense)
            .HasColumnName("base_defense")
            .IsRequired();
            
        builder.Property(e => e.BaseSpecialAttack)
            .HasColumnName("base_special_attack")
            .IsRequired();
            
        builder.Property(e => e.BaseSpecialDefense)
            .HasColumnName("base_special_defense")
            .IsRequired();
            
        builder.Property(e => e.BaseSpeed)
            .HasColumnName("base_speed")
            .IsRequired();
            
        builder.Property(e => e.CatchRate)
            .HasColumnName("catch_rate")
            .IsRequired();
            
        builder.Property(e => e.BaseExperience)
            .HasColumnName("base_experience")
            .IsRequired();
            
        builder.Property(e => e.GrowthRate)
            .HasColumnName("growth_rate")
            .HasMaxLength(20)
            .IsRequired();
            
        builder.Property(e => e.GenderRatio)
            .HasColumnName("gender_ratio")
            .IsRequired();
            
        builder.Property(e => e.ShinyRate)
            .HasColumnName("shiny_rate")
            .IsRequired();
            
        builder.Property(e => e.Ability1)
            .HasColumnName("ability_1")
            .HasMaxLength(50);
            
        builder.Property(e => e.Ability2)
            .HasColumnName("ability_2")
            .HasMaxLength(50);
            
        builder.Property(e => e.HiddenAbility)
            .HasColumnName("hidden_ability")
            .HasMaxLength(50);
            
        builder.Property(e => e.Looktype)
            .HasColumnName("looktype")
            .IsRequired();
            
        builder.Property(e => e.AddonLooktype)
            .HasColumnName("addon_looktype");
            
        builder.Property(e => e.DefaultAura)
            .HasColumnName("default_aura");
            
        builder.Property(e => e.Height)
            .HasColumnName("height")
            .HasColumnType("decimal(4,2)")
            .IsRequired();
            
        builder.Property(e => e.Weight)
            .HasColumnName("weight")
            .HasColumnType("decimal(5,2)")
            .IsRequired();
            
        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();
            
        builder.Property(e => e.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        // Unique constraint on pokedex_number
        builder.HasIndex(e => e.PokedexNumber)
            .IsUnique();
            
        // Unique constraint on name
        builder.HasIndex(e => e.Name)
            .IsUnique();
    }
}
