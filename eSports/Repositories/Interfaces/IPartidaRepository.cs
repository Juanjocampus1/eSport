using eSports.Entities;

namespace eSports.Repositories.Interfaces
{
    public interface IPartidaRepository : IRepository<Partida>
    {
        Task<IEnumerable<Partida>> GetPartidasConJugadorAsync();
        Task<Partida?> GetPartidaConJugadorAsync(int id);
        Task<IEnumerable<Partida>> GetPartidasPorJugadorAsync(int idJugador);
        Task<IEnumerable<Partida>> GetPartidasPorMapaAsync(string mapa);
        Task<IEnumerable<Partida>> GetPartidasPorFechaAsync(DateTime fecha);
    }
}
