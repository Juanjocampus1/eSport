using System.ComponentModel.DataAnnotations;

namespace eSports.DTOs
{
    public class JugadorDto
    {
        public int IdJugador { get; set; }

        [Required(ErrorMessage = "El nickname es obligatorio")]
        [StringLength(50, ErrorMessage = "El nickname no puede exceder 50 caracteres")]
        public string Nickname { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "El equipo no puede exceder 50 caracteres")]
        public string? Equipo { get; set; }

        [StringLength(50, ErrorMessage = "El país no puede exceder 50 caracteres")]
        public string? Pais { get; set; }

        [Range(1, 120, ErrorMessage = "La edad debe estar entre 1 y 120")]
        public int? Edad { get; set; }

        [Range(1, 100, ErrorMessage = "El nivel debe estar entre 1 y 100")]
        public int? Nivel { get; set; }

        public int Victorias { get; set; }
        public int Derrotas { get; set; }
    }
}
