using Microsoft.EntityFrameworkCore;
using eSports.DTOs;
using eSports.Repositories.Interfaces;
using eSports.Services.Interfaces;

namespace eSports.Services.Implementations
{
    public class ReporteService : IReporteService
    {
        private readonly IJugadorRepository _jugadorRepository;
        private readonly IPartidaRepository _partidaRepository;

        public ReporteService(IJugadorRepository jugadorRepository, IPartidaRepository partidaRepository)
        {
            _jugadorRepository = jugadorRepository;
            _partidaRepository = partidaRepository;
        }

        public async Task<IEnumerable<EstadisticasJugadorDto>> GetEstadisticasJugadoresAsync()
        {
            var jugadores = await _jugadorRepository.GetJugadoresConPartidasAsync();
            
            var estadisticas = jugadores.Select(j => CalcularEstadisticasJugador(j)).ToList();
            
            return estadisticas.OrderByDescending(e => e.PuntuacionTotal);
        }

        public async Task<EstadisticasJugadorDto?> GetEstadisticasJugadorAsync(int idJugador)
        {
            var jugador = await _jugadorRepository.GetJugadorConPartidasAsync(idJugador);
            
            if (jugador == null)
                return null;

            return CalcularEstadisticasJugador(jugador);
        }

        public async Task<IEnumerable<ComparativaDanoDto>> GetComparativaDanoAsync()
        {
            var jugadores = await _jugadorRepository.GetJugadoresConPartidasAsync();
            
            var comparativas = jugadores.Select(j => new ComparativaDanoDto
            {
                Nickname = j.Nickname,
                TotalDanoCausado = j.Partidas.Sum(p => p.DanoCausado ?? 0),
                TotalDanoRecibido = j.Partidas.Sum(p => p.DanoRecibido ?? 0),
                DiferenciaDano = j.Partidas.Sum(p => p.DanoCausado ?? 0) - j.Partidas.Sum(p => p.DanoRecibido ?? 0),
                RatioDano = j.Partidas.Sum(p => p.DanoRecibido ?? 0) > 0 
                    ? Math.Round((double)j.Partidas.Sum(p => p.DanoCausado ?? 0) / j.Partidas.Sum(p => p.DanoRecibido ?? 0), 2)
                    : 0
            }).ToList();

            return comparativas.OrderByDescending(c => c.DiferenciaDano);
        }

        public async Task<IEnumerable<Top5JugadorDto>> GetTop5JugadoresAsync()
        {
            var jugadores = await _jugadorRepository.GetJugadoresConPartidasAsync();
            
            var top5 = jugadores
                .Select(j => new Top5JugadorDto
                {
                    Nickname = j.Nickname,
                    Equipo = j.Equipo,
                    PuntuacionTotal = j.Partidas.Sum(p => p.Puntuacion ?? 0),
                    TotalPartidas = j.Partidas.Count,
                    PromedioPuntuacion = j.Partidas.Count > 0 
                        ? Math.Round(j.Partidas.Average(p => p.Puntuacion ?? 0), 2)
                        : 0
                })
                .OrderByDescending(t => t.PuntuacionTotal)
                .Take(5)
                .ToList();

            for (int i = 0; i < top5.Count; i++)
            {
                top5[i].Posicion = i + 1;
            }

            return top5;
        }

        public async Task<Dictionary<string, int>> GetPartidasPorMapaAsync()
        {
            var partidas = await _partidaRepository.GetAllAsync();
            
            return partidas
                .Where(p => !string.IsNullOrEmpty(p.Mapa))
                .GroupBy(p => p.Mapa!)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public async Task<Dictionary<string, double>> GetPromediosPorMapaAsync()
        {
            var partidas = await _partidaRepository.GetAllAsync();
            
            return partidas
                .Where(p => !string.IsNullOrEmpty(p.Mapa))
                .GroupBy(p => p.Mapa!)
                .ToDictionary(
                    g => g.Key, 
                    g => Math.Round(g.Average(p => p.Puntuacion ?? 0), 2)
                );
        }

        private EstadisticasJugadorDto CalcularEstadisticasJugador(Entities.Jugador jugador)
        {
            var totalPartidas = jugador.Partidas.Count;
            
            var estadisticas = new EstadisticasJugadorDto
            {
                IdJugador = jugador.IdJugador,
                Nickname = jugador.Nickname,
                Equipo = jugador.Equipo,
                Pais = jugador.Pais,
                TotalPartidas = totalPartidas
            };

            if (totalPartidas > 0)
            {
                estadisticas.PromedioAsesinatos = Math.Round(jugador.Partidas.Average(p => p.Asesinatos ?? 0), 2);
                estadisticas.PromedioMuertes = Math.Round(jugador.Partidas.Average(p => p.Muertes ?? 0), 2);
                estadisticas.PromedioAsistencias = Math.Round(jugador.Partidas.Average(p => p.Asistencias ?? 0), 2);
                estadisticas.PromedioDanoCausado = Math.Round(jugador.Partidas.Average(p => p.DanoCausado ?? 0), 2);
                estadisticas.PromedioDanoRecibido = Math.Round(jugador.Partidas.Average(p => p.DanoRecibido ?? 0), 2);
                estadisticas.PromedioPuntuacion = Math.Round(jugador.Partidas.Average(p => p.Puntuacion ?? 0), 2);
                estadisticas.PuntuacionTotal = jugador.Partidas.Sum(p => p.Puntuacion ?? 0);

                var totalDanoCausado = jugador.Partidas.Sum(p => p.DanoCausado ?? 0);
                var totalDanoRecibido = jugador.Partidas.Sum(p => p.DanoRecibido ?? 0);
                estadisticas.RatioDanoEfectividad = totalDanoRecibido > 0 
                    ? Math.Round((double)totalDanoCausado / totalDanoRecibido, 2)
                    : 0;

                var totalMuertes = jugador.Partidas.Sum(p => p.Muertes ?? 0);
                var totalAsesinatos = jugador.Partidas.Sum(p => p.Asesinatos ?? 0);
                var totalAsistencias = jugador.Partidas.Sum(p => p.Asistencias ?? 0);
                estadisticas.KDA = totalMuertes > 0 
                    ? Math.Round((double)(totalAsesinatos + totalAsistencias) / totalMuertes, 2)
                    : 0;
            }

            return estadisticas;
        }
    }
}
