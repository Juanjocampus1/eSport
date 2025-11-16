using eSports.DTOs;

namespace eSports.Services.Interfaces
{
    public interface IJugadorService
    {
        Task<IEnumerable<JugadorDto>> GetAllJugadoresAsync();
        Task<JugadorDto?> GetJugadorByIdAsync(int id);
        Task<JugadorDto> CreateJugadorAsync(JugadorDto jugadorDto);
        Task UpdateJugadorAsync(int id, JugadorDto jugadorDto);
        Task DeleteJugadorAsync(int id);
        Task<bool> ExistsJugadorAsync(int id);
    }
}
