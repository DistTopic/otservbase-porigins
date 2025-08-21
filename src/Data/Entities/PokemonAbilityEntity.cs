using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

[Table("pokemon_abilities")]
public class PokemonAbilityEntity
{
    [Key]
    [Column("id")]
    [MaxLength(36)]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Column("name")]
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Column("description")]
    public string? Description { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

[Table("pokemon_species_abilities")]
public class PokemonSpeciesAbilityEntity
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("pokemon_species_id")]
    public int PokemonSpeciesId { get; set; }

    [Column("ability_id")]
    [MaxLength(36)]
    public string AbilityId { get; set; } = string.Empty;

    [Column("slot_number")]
    public byte SlotNumber { get; set; } // 1 = Primary, 2 = Secondary, 3 = Hidden

    [Column("probability_percentage")]
    [Column(TypeName = "decimal(5,2)")]
    public decimal ProbabilityPercentage { get; set; } = 50.00m;

    [ForeignKey("PokemonSpeciesId")]
    public PokemonSpeciesEntity? PokemonSpecies { get; set; }

    [ForeignKey("AbilityId")]
    public PokemonAbilityEntity? Ability { get; set; }
}
