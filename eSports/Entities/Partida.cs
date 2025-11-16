using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eSports.Entities
{
    [Table("partida")]
    public class Partida
    {
        [Key]
        [Column("id_partida")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdPartida { get; set; }

        [Required]
        [Column("id_jugador")]
        public int IdJugador { get; set; }

        [Required]
        [Column("fecha_partida")]
        public DateTime FechaPartida { get; set; }

        [Column("mapa")]
        [StringLength(50)]
        public string? Mapa { get; set; }

        [Column("duracion_min")]
        public int? DuracionMin { get; set; }

        [Column("puntuacion")]
        public int? Puntuacion { get; set; }

        [Column("asesinatos")]
        public int? Asesinatos { get; set; }

        [Column("muertes")]
        public int? Muertes { get; set; }

        [Column("asistencias")]
        public int? Asistencias { get; set; }

        [Column("dano_causado")]
        public int? DanoCausado { get; set; }

        [Column("dano_recibido")]
        public int? DanoRecibido { get; set; }

        [Column("objetivos_capturados")]
        public int? ObjetivosCapturaros { get; set; }

        [Column("curaciones")]
        public int? Curaciones { get; set; }

        [Column("experiencia_obtenida")]
        public int? ExperienciaObtenida { get; set; }

        // Relación con Jugador
        [ForeignKey("IdJugador")]
        public virtual Jugador? Jugador { get; set; }
    }
}
