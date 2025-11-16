using eSports.DTOs;

namespace eSports.Services.Interfaces
{
    public interface IPartidaService
    {
        Task<IEnumerable<PartidaDto>> GetAllPartidasAsync();
        Task<PartidaDto?> GetPartidaByIdAsync(int id);
        Task<IEnumerable<PartidaDto>> GetPartidasPorJugadorAsync(int idJugador);
        Task<PartidaDto> CreatePartidaAsync(PartidaDto partidaDto);
        Task UpdatePartidaAsync(int id, PartidaDto partidaDto);
        Task DeletePartidaAsync(int id);
        Task<bool> ExistsPartidaAsync(int id);
    }
}
