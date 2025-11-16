using eSports.Entities;

namespace eSports.Repositories.Interfaces
{
    public interface IJugadorRepository : IRepository<Jugador>
    {
        Task<IEnumerable<Jugador>> GetJugadoresConPartidasAsync();
        Task<Jugador?> GetJugadorConPartidasAsync(int id);
        Task<IEnumerable<Jugador>> GetJugadoresPorEquipoAsync(string equipo);
        Task<IEnumerable<Jugador>> GetJugadoresPorPaisAsync(string pais);
    }
}
