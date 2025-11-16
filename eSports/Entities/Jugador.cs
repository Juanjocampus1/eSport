using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eSports.Entities
{
    [Table("jugador")]
    public class Jugador
    {
        [Key]
        [Column("id_jugador")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdJugador { get; set; }

        [Required]
        [Column("nickname")]
        [StringLength(50)]
        public string Nickname { get; set; } = string.Empty;

        [Column("equipo")]
        [StringLength(50)]
        public string? Equipo { get; set; }

        [Column("pais")]
        [StringLength(50)]
        public string? Pais { get; set; }

        [Column("edad")]
        public int? Edad { get; set; }

        [Column("nivel")]
        [Range(1, 100)]
        public int? Nivel { get; set; }

        [Column("victorias")]
        public int Victorias { get; set; } = 0;

        [Column("derrotas")]
        public int Derrotas { get; set; } = 0;

        // Relación con Partidas
        public virtual ICollection<Partida> Partidas { get; set; } = new List<Partida>();
    }
}
