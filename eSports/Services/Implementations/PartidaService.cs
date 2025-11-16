using eSports.DTOs;
using eSports.Entities;
using eSports.Repositories.Interfaces;
using eSports.Services.Interfaces;

namespace eSports.Services.Implementations
{
    public class PartidaService : IPartidaService
    {
        private readonly IPartidaRepository _partidaRepository;

        public PartidaService(IPartidaRepository partidaRepository)
        {
            _partidaRepository = partidaRepository;
        }

        public async Task<IEnumerable<PartidaDto>> GetAllPartidasAsync()
        {
            var partidas = await _partidaRepository.GetPartidasConJugadorAsync();
            return partidas.Select(p => MapToDto(p));
        }

        public async Task<PartidaDto?> GetPartidaByIdAsync(int id)
        {
            var partida = await _partidaRepository.GetPartidaConJugadorAsync(id);
            return partida != null ? MapToDto(partida) : null;
        }

        public async Task<IEnumerable<PartidaDto>> GetPartidasPorJugadorAsync(int idJugador)
        {
            var partidas = await _partidaRepository.GetPartidasPorJugadorAsync(idJugador);
            return partidas.Select(p => MapToDto(p));
        }

        public async Task<PartidaDto> CreatePartidaAsync(PartidaDto partidaDto)
        {
            var partida = MapToEntity(partidaDto);
            var createdPartida = await _partidaRepository.AddAsync(partida);
            return MapToDto(createdPartida);
        }

        public async Task UpdatePartidaAsync(int id, PartidaDto partidaDto)
        {
            var partida = await _partidaRepository.GetByIdAsync(id);
            if (partida == null)
                throw new KeyNotFoundException($"Partida con ID {id} no encontrada");

            partida.IdJugador = partidaDto.IdJugador;
            partida.FechaPartida = partidaDto.FechaPartida;
            partida.Mapa = partidaDto.Mapa;
            partida.DuracionMin = partidaDto.DuracionMin;
            partida.Puntuacion = partidaDto.Puntuacion;
            partida.Asesinatos = partidaDto.Asesinatos;
            partida.Muertes = partidaDto.Muertes;
            partida.Asistencias = partidaDto.Asistencias;
            partida.DanoCausado = partidaDto.DanoCausado;
            partida.DanoRecibido = partidaDto.DanoRecibido;
            partida.ObjetivosCapturaros = partidaDto.ObjetivosCapturaros;
            partida.Curaciones = partidaDto.Curaciones;
            partida.ExperienciaObtenida = partidaDto.ExperienciaObtenida;

            await _partidaRepository.UpdateAsync(partida);
        }

        public async Task DeletePartidaAsync(int id)
        {
            await _partidaRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsPartidaAsync(int id)
        {
            return await _partidaRepository.ExistsAsync(id);
        }

        private PartidaDto MapToDto(Partida partida)
        {
            return new PartidaDto
            {
                IdPartida = partida.IdPartida,
                IdJugador = partida.IdJugador,
                FechaPartida = partida.FechaPartida,
                Mapa = partida.Mapa,
                DuracionMin = partida.DuracionMin,
                Puntuacion = partida.Puntuacion,
                Asesinatos = partida.Asesinatos,
                Muertes = partida.Muertes,
                Asistencias = partida.Asistencias,
                DanoCausado = partida.DanoCausado,
                DanoRecibido = partida.DanoRecibido,
                ObjetivosCapturaros = partida.ObjetivosCapturaros,
                Curaciones = partida.Curaciones,
                ExperienciaObtenida = partida.ExperienciaObtenida,
                NicknameJugador = partida.Jugador?.Nickname
            };
        }

        private Partida MapToEntity(PartidaDto dto)
        {
            return new Partida
            {
                IdPartida = dto.IdPartida,
                IdJugador = dto.IdJugador,
                FechaPartida = dto.FechaPartida,
                Mapa = dto.Mapa,
                DuracionMin = dto.DuracionMin,
                Puntuacion = dto.Puntuacion,
                Asesinatos = dto.Asesinatos,
                Muertes = dto.Muertes,
                Asistencias = dto.Asistencias,
                DanoCausado = dto.DanoCausado,
                DanoRecibido = dto.DanoRecibido,
                ObjetivosCapturaros = dto.ObjetivosCapturaros,
                Curaciones = dto.Curaciones,
                ExperienciaObtenida = dto.ExperienciaObtenida
            };
        }
    }
}
