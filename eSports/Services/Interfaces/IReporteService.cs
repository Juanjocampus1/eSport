using eSports.DTOs;

namespace eSports.Services.Interfaces
{
    public interface IReporteService
    {
        Task<IEnumerable<EstadisticasJugadorDto>> GetEstadisticasJugadoresAsync();
        Task<EstadisticasJugadorDto?> GetEstadisticasJugadorAsync(int idJugador);
        Task<IEnumerable<ComparativaDanoDto>> GetComparativaDanoAsync();
        Task<IEnumerable<Top5JugadorDto>> GetTop5JugadoresAsync();
        Task<Dictionary<string, int>> GetPartidasPorMapaAsync();
        Task<Dictionary<string, double>> GetPromediosPorMapaAsync();
    }
}
