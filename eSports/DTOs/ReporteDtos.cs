namespace eSports.DTOs
{
    public class EstadisticasJugadorDto
    {
        public int IdJugador { get; set; }
        public string Nickname { get; set; } = string.Empty;
        public string? Equipo { get; set; }
        public string? Pais { get; set; }
        public int TotalPartidas { get; set; }
        public double PromedioAsesinatos { get; set; }
        public double PromedioMuertes { get; set; }
        public double PromedioAsistencias { get; set; }
        public double PromedioDanoCausado { get; set; }
        public double PromedioDanoRecibido { get; set; }
        public double PromedioPuntuacion { get; set; }
        public int PuntuacionTotal { get; set; }
        public double RatioDanoEfectividad { get; set; }
        public double KDA { get; set; } // (Kills + Assists) / Deaths
    }

    public class ComparativaDanoDto
    {
        public string Nickname { get; set; } = string.Empty;
        public int TotalDanoCausado { get; set; }
        public int TotalDanoRecibido { get; set; }
        public int DiferenciaDano { get; set; }
        public double RatioDano { get; set; }
    }

    public class Top5JugadorDto
    {
        public int Posicion { get; set; }
        public string Nickname { get; set; } = string.Empty;
        public string? Equipo { get; set; }
        public int PuntuacionTotal { get; set; }
        public int TotalPartidas { get; set; }
        public double PromedioPuntuacion { get; set; }
    }
}
