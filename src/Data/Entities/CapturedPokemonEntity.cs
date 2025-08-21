using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

[Table("captured_pokemons")]
public class CapturedPokemonEntity
{
    [Key]
    [Column("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Column("player_id")]
    public int PlayerId { get; set; }

    [Column("pokemon_name")]
    [Required]
    [MaxLength(100)]
    public string PokemonName { get; set; } = string.Empty;

    [Column("nickname")]
    [MaxLength(50)]
    public string? Nickname { get; set; }

    [Column("level")]
    public int Level { get; set; } = 1;

    [Column("experience")]
    public long Experience { get; set; } = 0;

    [Column("current_health")]
    public int CurrentHealth { get; set; }

    [Column("max_health")]
    public int MaxHealth { get; set; }

    // Stats
    [Column("attack")]
    public int Attack { get; set; } = 10;

    [Column("defense")]
    public int Defense { get; set; } = 10;

    [Column("special_attack")]
    public int SpecialAttack { get; set; } = 10;

    [Column("special_defense")]
    public int SpecialDefense { get; set; } = 10;

    [Column("speed")]
    public int Speed { get; set; } = 10;

    [Column("hp_stat")]
    public int HpStat { get; set; } = 10;

    // IVs (Individual Values)
    [Column("iv_attack")]
    public byte IVAttack { get; set; } = 0;

    [Column("iv_defense")]
    public byte IVDefense { get; set; } = 0;

    [Column("iv_special_attack")]
    public byte IVSpecialAttack { get; set; } = 0;

    [Column("iv_special_defense")]
    public byte IVSpecialDefense { get; set; } = 0;

    [Column("iv_speed")]
    public byte IVSpeed { get; set; } = 0;

    [Column("iv_hp")]
    public byte IVHp { get; set; } = 0;

    // EVs (Effort Values)
    [Column("ev_attack")]
    public byte EVAttack { get; set; } = 0;

    [Column("ev_defense")]
    public byte EVDefense { get; set; } = 0;

    [Column("ev_special_attack")]
    public byte EVSpecialAttack { get; set; } = 0;

    [Column("ev_special_defense")]
    public byte EVSpecialDefense { get; set; } = 0;

    [Column("ev_speed")]
    public byte EVSpeed { get; set; } = 0;

    [Column("ev_hp")]
    public byte EVHp { get; set; } = 0;

    [Column("nature")]
    [MaxLength(20)]
    public string Nature { get; set; } = "Hardy";

    [Column("ability")]
    [MaxLength(50)]
    public string? Ability { get; set; }

    [Column("gender")]
    public byte Gender { get; set; } = 0; // 0 = Genderless, 1 = Male, 2 = Female

    [Column("is_shiny")]
    public bool IsShiny { get; set; } = false;

    [Column("happiness")]
    public byte Happiness { get; set; } = 50;

    [Column("held_item_1")]
    [MaxLength(100)]
    public string? HeldItem1 { get; set; }

    [Column("held_item_2")]
    [MaxLength(100)]
    public string? HeldItem2 { get; set; }

    [Column("tm_move_1")]
    [MaxLength(50)]
    public string? TmMove1 { get; set; }

    [Column("tm_move_2")]
    [MaxLength(50)]
    public string? TmMove2 { get; set; }

    [Column("pokeball_type")]
    [MaxLength(50)]
    public string PokeballType { get; set; } = "pokeball";

    [Column("is_active")]
    public bool IsActive { get; set; } = false;

    [Column("expires_at")]
    public DateTime? ExpiresAt { get; set; }

    [Column("looktype")]
    public ushort? Looktype { get; set; }

    [Column("aura")]
    public ushort? Aura { get; set; }

    [Column("addon")]
    public ushort? Addon { get; set; }

    [Column("looktype")]
    public ushort? Looktype { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [Column("captured_at")]
    public DateTime CapturedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("PlayerId")]
    public PlayerEntity? Player { get; set; }
}
