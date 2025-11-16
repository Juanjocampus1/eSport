using eSports.DTOs;
using eSports.Entities;
using eSports.Repositories.Interfaces;
using eSports.Services.Interfaces;

namespace eSports.Services.Implementations
{
    public class JugadorService : IJugadorService
    {
        private readonly IJugadorRepository _jugadorRepository;

        public JugadorService(IJugadorRepository jugadorRepository)
        {
            _jugadorRepository = jugadorRepository;
        }

        public async Task<IEnumerable<JugadorDto>> GetAllJugadoresAsync()
        {
            var jugadores = await _jugadorRepository.GetAllAsync();
            return jugadores.Select(j => MapToDto(j));
        }

        public async Task<JugadorDto?> GetJugadorByIdAsync(int id)
        {
            var jugador = await _jugadorRepository.GetByIdAsync(id);
            return jugador != null ? MapToDto(jugador) : null;
        }

        public async Task<JugadorDto> CreateJugadorAsync(JugadorDto jugadorDto)
        {
            var jugador = MapToEntity(jugadorDto);
            var createdJugador = await _jugadorRepository.AddAsync(jugador);
            return MapToDto(createdJugador);
        }

        public async Task UpdateJugadorAsync(int id, JugadorDto jugadorDto)
        {
            var jugador = await _jugadorRepository.GetByIdAsync(id);
            if (jugador == null)
                throw new KeyNotFoundException($"Jugador con ID {id} no encontrado");

            jugador.Nickname = jugadorDto.Nickname;
            jugador.Equipo = jugadorDto.Equipo;
            jugador.Pais = jugadorDto.Pais;
            jugador.Edad = jugadorDto.Edad;
            jugador.Nivel = jugadorDto.Nivel;
            jugador.Victorias = jugadorDto.Victorias;
            jugador.Derrotas = jugadorDto.Derrotas;

            await _jugadorRepository.UpdateAsync(jugador);
        }

        public async Task DeleteJugadorAsync(int id)
        {
            await _jugadorRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsJugadorAsync(int id)
        {
            return await _jugadorRepository.ExistsAsync(id);
        }

        private JugadorDto MapToDto(Jugador jugador)
        {
            return new JugadorDto
            {
                IdJugador = jugador.IdJugador,
                Nickname = jugador.Nickname,
                Equipo = jugador.Equipo,
                Pais = jugador.Pais,
                Edad = jugador.Edad,
                Nivel = jugador.Nivel,
                Victorias = jugador.Victorias,
                Derrotas = jugador.Derrotas
            };
        }

        private Jugador MapToEntity(JugadorDto dto)
        {
            return new Jugador
            {
                IdJugador = dto.IdJugador,
                Nickname = dto.Nickname,
                Equipo = dto.Equipo,
                Pais = dto.Pais,
                Edad = dto.Edad,
                Nivel = dto.Nivel,
                Victorias = dto.Victorias,
                Derrotas = dto.Derrotas
            };
        }
    }
}
