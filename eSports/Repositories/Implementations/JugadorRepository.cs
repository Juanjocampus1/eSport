using Microsoft.EntityFrameworkCore;
using eSports.Data;
using eSports.Entities;
using eSports.Repositories.Interfaces;

namespace eSports.Repositories.Implementations
{
    public class JugadorRepository : Repository<Jugador>, IJugadorRepository
    {
        public JugadorRepository(TorneoEsportsContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Jugador>> GetJugadoresConPartidasAsync()
        {
            return await _dbSet
                .Include(j => j.Partidas)
                .ToListAsync();
        }

        public async Task<Jugador?> GetJugadorConPartidasAsync(int id)
        {
            return await _dbSet
                .Include(j => j.Partidas)
                .FirstOrDefaultAsync(j => j.IdJugador == id);
        }

        public async Task<IEnumerable<Jugador>> GetJugadoresPorEquipoAsync(string equipo)
        {
            return await _dbSet
                .Where(j => j.Equipo == equipo)
                .ToListAsync();
        }

        public async Task<IEnumerable<Jugador>> GetJugadoresPorPaisAsync(string pais)
        {
            return await _dbSet
                .Where(j => j.Pais == pais)
                .ToListAsync();
        }
    }
}
