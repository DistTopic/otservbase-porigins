using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

[Table("pokemon_species")]
public class PokemonSpeciesEntity
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Column("pokedex_number")]
    public int PokedexNumber { get; set; }

    [Column("type_1")]
    [Required]
    [MaxLength(20)]
    public string Type1 { get; set; } = string.Empty;

    [Column("type_2")]
    [MaxLength(20)]
    public string? Type2 { get; set; }

    // Base stats
    [Column("base_hp")]
    public int BaseHp { get; set; } = 50;

    [Column("base_attack")]
    public int BaseAttack { get; set; } = 50;

    [Column("base_defense")]
    public int BaseDefense { get; set; } = 50;

    [Column("base_special_attack")]
    public int BaseSpecialAttack { get; set; } = 50;

    [Column("base_special_defense")]
    public int BaseSpecialDefense { get; set; } = 50;

    [Column("base_speed")]
    public int BaseSpeed { get; set; } = 50;

    [Column("catch_rate")]
    public int CatchRate { get; set; } = 45;

    [Column("base_experience")]
    public int BaseExperience { get; set; } = 64;

    [Column("growth_rate")]
    [MaxLength(20)]
    public string GrowthRate { get; set; } = "Medium Fast";

    [Column("gender_ratio")]
    public int GenderRatio { get; set; } = 50; // Percentage of males, -1 for genderless

    [Column("shiny_rate")]
    public int ShinyRate { get; set; } = 4096; // 1 in X chance, 0 = cannot be shiny

    [Column("ability_1")]
    [MaxLength(50)]
    public string? Ability1 { get; set; }

    [Column("ability_2")]
    [MaxLength(50)]
    public string? Ability2 { get; set; }

    [Column("hidden_ability")]
    [MaxLength(50)]
    public string? HiddenAbility { get; set; }

    [Column("looktype")]
    public int Looktype { get; set; } = 62;

    [Column("addon_looktype")]
    public int? AddonLooktype { get; set; }

    [Column("default_aura")]
    public ushort? DefaultAura { get; set; }

    [Column("height")]
    [Column(TypeName = "decimal(4,2)")]
    public decimal Height { get; set; } = 1.0m;

    [Column("weight")]
    [Column(TypeName = "decimal(5,2)")]
    public decimal Weight { get; set; } = 10.0m;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
