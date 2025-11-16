using System.ComponentModel.DataAnnotations;

namespace eSports.DTOs
{
    public class PartidaDto
    {
        public int IdPartida { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un jugador")]
        public int IdJugador { get; set; }

        [Required(ErrorMessage = "La fecha de la partida es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime FechaPartida { get; set; }

        [StringLength(50, ErrorMessage = "El mapa no puede exceder 50 caracteres")]
        public string? Mapa { get; set; }

        [Range(1, 300, ErrorMessage = "La duración debe estar entre 1 y 300 minutos")]
        public int? DuracionMin { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "La puntuación debe ser positiva")]
        public int? Puntuacion { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Los asesinatos deben ser positivos")]
        public int? Asesinatos { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Las muertes deben ser positivas")]
        public int? Muertes { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Las asistencias deben ser positivas")]
        public int? Asistencias { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El daño causado debe ser positivo")]
        public int? DanoCausado { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El daño recibido debe ser positivo")]
        public int? DanoRecibido { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Los objetivos capturados deben ser positivos")]
        public int? ObjetivosCapturaros { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Las curaciones deben ser positivas")]
        public int? Curaciones { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "La experiencia obtenida debe ser positiva")]
        public int? ExperienciaObtenida { get; set; }

        // Información del jugador para mostrar
        public string? NicknameJugador { get; set; }
    }
}
