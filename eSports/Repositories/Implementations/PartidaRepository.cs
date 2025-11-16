using Microsoft.EntityFrameworkCore;
using eSports.Data;
using eSports.Entities;
using eSports.Repositories.Interfaces;

namespace eSports.Repositories.Implementations
{
    public class PartidaRepository : Repository<Partida>, IPartidaRepository
    {
        public PartidaRepository(TorneoEsportsContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Partida>> GetPartidasConJugadorAsync()
        {
            return await _dbSet
                .Include(p => p.Jugador)
                .OrderByDescending(p => p.FechaPartida)
                .ToListAsync();
        }

        public async Task<Partida?> GetPartidaConJugadorAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Jugador)
                .FirstOrDefaultAsync(p => p.IdPartida == id);
        }

        public async Task<IEnumerable<Partida>> GetPartidasPorJugadorAsync(int idJugador)
        {
            return await _dbSet
                .Include(p => p.Jugador)
                .Where(p => p.IdJugador == idJugador)
                .OrderByDescending(p => p.FechaPartida)
                .ToListAsync();
        }

        public async Task<IEnumerable<Partida>> GetPartidasPorMapaAsync(string mapa)
        {
            return await _dbSet
                .Include(p => p.Jugador)
                .Where(p => p.Mapa == mapa)
                .OrderByDescending(p => p.FechaPartida)
                .ToListAsync();
        }

        public async Task<IEnumerable<Partida>> GetPartidasPorFechaAsync(DateTime fecha)
        {
            return await _dbSet
                .Include(p => p.Jugador)
                .Where(p => p.FechaPartida.Date == fecha.Date)
                .ToListAsync();
        }
    }
}
