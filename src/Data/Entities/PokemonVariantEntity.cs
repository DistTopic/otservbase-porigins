using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

[Table("pokemon_variants")]
public class PokemonVariantEntity
{
    [Key]
    [Column("id")]
    [MaxLength(36)]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Column("base_pokemon_species_id")]
    public int BasePokemonSpeciesId { get; set; }

    [Column("variant_name")]
    [Required]
    [MaxLength(100)]
    public string VariantName { get; set; } = string.Empty;

    [Column("is_shiny")]
    public bool IsShiny { get; set; } = false;

    // Appearance overrides
    [Column("looktype")]
    public int? Looktype { get; set; }

    [Column("addon_looktype")]
    public int? AddonLooktype { get; set; }

    [Column("aura")]
    public ushort? Aura { get; set; }

    // Stat modifiers (multipliers, 1.0 = no change)
    [Column("hp_modifier")]
    [Column(TypeName = "decimal(3,2)")]
    public decimal HpModifier { get; set; } = 1.00m;

    [Column("attack_modifier")]
    [Column(TypeName = "decimal(3,2)")]
    public decimal AttackModifier { get; set; } = 1.00m;

    [Column("defense_modifier")]
    [Column(TypeName = "decimal(3,2)")]
    public decimal DefenseModifier { get; set; } = 1.00m;

    [Column("special_attack_modifier")]
    [Column(TypeName = "decimal(3,2)")]
    public decimal SpecialAttackModifier { get; set; } = 1.00m;

    [Column("special_defense_modifier")]
    [Column(TypeName = "decimal(3,2)")]
    public decimal SpecialDefenseModifier { get; set; } = 1.00m;

    [Column("speed_modifier")]
    [Column(TypeName = "decimal(3,2)")]
    public decimal SpeedModifier { get; set; } = 1.00m;

    // Type overrides (for regional forms)
    [Column("type_1_override")]
    [MaxLength(20)]
    public string? Type1Override { get; set; }

    [Column("type_2_override")]
    [MaxLength(20)]
    public string? Type2Override { get; set; }

    // Spawn rate (1 in X chance)
    [Column("spawn_rate")]
    public int SpawnRate { get; set; } = 1;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey("BasePokemonSpeciesId")]
    public PokemonSpeciesEntity? BasePokemonSpecies { get; set; }
}
