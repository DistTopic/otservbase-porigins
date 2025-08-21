using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

[Table("pokemon_moves")]
public class PokemonMoveEntity
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Column("type")]
    [Required]
    [MaxLength(20)]
    public string Type { get; set; } = string.Empty;

    [Column("category")]
    [Required]
    [MaxLength(20)]
    public string Category { get; set; } = string.Empty; // Physical, Special, Status

    [Column("power")]
    public int? Power { get; set; }

    [Column("accuracy")]
    public int Accuracy { get; set; } = 100;

    [Column("pp")]
    public int PP { get; set; } = 10;

    [Column("description")]
    public string? Description { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

[Table("pokemon_species_moves")]
public class PokemonSpeciesMoveEntity
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("pokemon_species_id")]
    public int PokemonSpeciesId { get; set; }

    [Column("move_id")]
    public int MoveId { get; set; }

    [Column("learn_level")]
    public int LearnLevel { get; set; } = 1;

    [Column("learn_method")]
    [MaxLength(20)]
    public string LearnMethod { get; set; } = "Level"; // Level, TM, Egg, Tutor

    [ForeignKey("PokemonSpeciesId")]
    public PokemonSpeciesEntity? PokemonSpecies { get; set; }

    [ForeignKey("MoveId")]
    public PokemonMoveEntity? Move { get; set; }
}
