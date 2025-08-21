using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Database;

namespace PoriginsServer.Data.Configurations;

public class CapturedPokemonEntityConfiguration : IEntityTypeConfiguration<CapturedPokemonEntity>
{
    public void Configure(EntityTypeBuilder<CapturedPokemonEntity> builder)
    {
        builder.ToTable("captured_pokemons");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Id)
            .HasColumnName("id")
            .HasMaxLength(36)
            .IsRequired();
            
        builder.Property(e => e.PlayerId)
            .HasColumnName("player_id")
            .IsRequired();
            
        builder.Property(e => e.PokemonName)
            .HasColumnName("pokemon_name")
            .HasMaxLength(100)
            .IsRequired();
            
        builder.Property(e => e.Nickname)
            .HasColumnName("nickname")
            .HasMaxLength(50);
            
        builder.Property(e => e.Level)
            .HasColumnName("level")
            .IsRequired();
            
        builder.Property(e => e.Experience)
            .HasColumnName("experience")
            .IsRequired();
            
        builder.Property(e => e.CurrentHealth)
            .HasColumnName("current_health")
            .IsRequired();
            
        builder.Property(e => e.MaxHealth)
            .HasColumnName("max_health")
            .IsRequired();
            
        builder.Property(e => e.Attack)
            .HasColumnName("attack")
            .IsRequired();
            
        builder.Property(e => e.Defense)
            .HasColumnName("defense")
            .IsRequired();
            
        builder.Property(e => e.SpecialAttack)
            .HasColumnName("special_attack")
            .IsRequired();
            
        builder.Property(e => e.SpecialDefense)
            .HasColumnName("special_defense")
            .IsRequired();
            
        builder.Property(e => e.Speed)
            .HasColumnName("speed")
            .IsRequired();
            
        builder.Property(e => e.HpStat)
            .HasColumnName("hp_stat")
            .IsRequired();
            
        builder.Property(e => e.IVAttack)
            .HasColumnName("iv_attack")
            .IsRequired();
            
        builder.Property(e => e.IVDefense)
            .HasColumnName("iv_defense")
            .IsRequired();
            
        builder.Property(e => e.IVSpecialAttack)
            .HasColumnName("iv_special_attack")
            .IsRequired();
            
        builder.Property(e => e.IVSpecialDefense)
            .HasColumnName("iv_special_defense")
            .IsRequired();
            
        builder.Property(e => e.IVSpeed)
            .HasColumnName("iv_speed")
            .IsRequired();
            
        builder.Property(e => e.IVHp)
            .HasColumnName("iv_hp")
            .IsRequired();
            
        builder.Property(e => e.EVAttack)
            .HasColumnName("ev_attack")
            .IsRequired();
            
        builder.Property(e => e.EVDefense)
            .HasColumnName("ev_defense")
            .IsRequired();
            
        builder.Property(e => e.EVSpecialAttack)
            .HasColumnName("ev_special_attack")
            .IsRequired();
            
        builder.Property(e => e.EVSpecialDefense)
            .HasColumnName("ev_special_defense")
            .IsRequired();
            
        builder.Property(e => e.EVSpeed)
            .HasColumnName("ev_speed")
            .IsRequired();
            
        builder.Property(e => e.EVHp)
            .HasColumnName("ev_hp")
            .IsRequired();
            
        builder.Property(e => e.Nature)
            .HasColumnName("nature")
            .HasMaxLength(20)
            .IsRequired();
            
        builder.Property(e => e.Ability)
            .HasColumnName("ability")
            .HasMaxLength(50);
            
        builder.Property(e => e.Gender)
            .HasColumnName("gender")
            .IsRequired();
            
        builder.Property(e => e.IsShiny)
            .HasColumnName("is_shiny")
            .IsRequired();
            
        builder.Property(e => e.Happiness)
            .HasColumnName("happiness")
            .IsRequired();
            
        builder.Property(e => e.HeldItem1)
            .HasColumnName("held_item_1")
            .HasMaxLength(100);
            
        builder.Property(e => e.HeldItem2)
            .HasColumnName("held_item_2")
            .HasMaxLength(100);
            
        builder.Property(e => e.TmMove1)
            .HasColumnName("tm_move_1")
            .HasMaxLength(50);
            
        builder.Property(e => e.TmMove2)
            .HasColumnName("tm_move_2")
            .HasMaxLength(50);
            
        builder.Property(e => e.PokeballType)
            .HasColumnName("pokeball_type")
            .HasMaxLength(50)
            .IsRequired();
            
        builder.Property(e => e.IsActive)
            .HasColumnName("is_active")
            .IsRequired();
            
        builder.Property(e => e.ExpiresAt)
            .HasColumnName("expires_at");
            
        builder.Property(e => e.Looktype)
            .HasColumnName("looktype");
            
        builder.Property(e => e.Aura)
            .HasColumnName("aura");
            
        builder.Property(e => e.Addon)
            .HasColumnName("addon");
            
        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();
            
        builder.Property(e => e.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();
            
        builder.Property(e => e.CapturedAt)
            .HasColumnName("captured_at")
            .IsRequired();

        // Index on player_id for better query performance
        builder.HasIndex(e => e.PlayerId);
        
        // Index on pokemon_name for better query performance
        builder.HasIndex(e => e.PokemonName);
    }
}
