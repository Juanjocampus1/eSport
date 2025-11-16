using Microsoft.EntityFrameworkCore;
using eSports.Entities;

namespace eSports.Data
{
    public class TorneoEsportsContext : DbContext
    {
        public TorneoEsportsContext(DbContextOptions<TorneoEsportsContext> options) : base(options)
        {
        }

        public DbSet<Jugador> Jugadores { get; set; }
        public DbSet<Partida> Partidas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de Jugador
            modelBuilder.Entity<Jugador>(entity =>
            {
                entity.HasKey(j => j.IdJugador);
                entity.Property(j => j.Nickname).IsRequired().HasMaxLength(50);
                entity.Property(j => j.Equipo).HasMaxLength(50);
                entity.Property(j => j.Pais).HasMaxLength(50);
                entity.Property(j => j.Victorias).HasDefaultValue(0);
                entity.Property(j => j.Derrotas).HasDefaultValue(0);

                entity.HasMany(j => j.Partidas)
                      .WithOne(p => p.Jugador)
                      .HasForeignKey(p => p.IdJugador)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuración de Partida
            modelBuilder.Entity<Partida>(entity =>
            {
                entity.HasKey(p => p.IdPartida);
                entity.Property(p => p.FechaPartida).IsRequired();
                entity.Property(p => p.Mapa).HasMaxLength(50);
            });

            // Datos de prueba (Seed Data)
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Insertar jugadores
            modelBuilder.Entity<Jugador>().HasData(
                new Jugador { IdJugador = 1, Nickname = "ShadowWolf", Equipo = "Team Eclipse", Pais = "España", Edad = 22, Nivel = 87, Victorias = 54, Derrotas = 23 },
                new Jugador { IdJugador = 2, Nickname = "NovaStrike", Equipo = "Red Dragons", Pais = "México", Edad = 25, Nivel = 92, Victorias = 68, Derrotas = 30 },
                new Jugador { IdJugador = 3, Nickname = "LunaByte", Equipo = "Sky Hunters", Pais = "Argentina", Edad = 19, Nivel = 75, Victorias = 40, Derrotas = 35 },
                new Jugador { IdJugador = 4, Nickname = "IronPulse", Equipo = "Blue Titans", Pais = "Chile", Edad = 27, Nivel = 81, Victorias = 59, Derrotas = 27 }
            );

            // Insertar partidas
            modelBuilder.Entity<Partida>().HasData(
                // Jugador 1 - ShadowWolf
                new Partida { IdPartida = 1, IdJugador = 1, FechaPartida = new DateTime(2025, 11, 1), Mapa = "Infernal Arena", DuracionMin = 28, Puntuacion = 2450, Asesinatos = 12, Muertes = 5, Asistencias = 6, DanoCausado = 3400, DanoRecibido = 2200, ObjetivosCapturaros = 2, Curaciones = 500, ExperienciaObtenida = 900 },
                new Partida { IdPartida = 2, IdJugador = 1, FechaPartida = new DateTime(2025, 11, 2), Mapa = "Frozen City", DuracionMin = 31, Puntuacion = 2900, Asesinatos = 15, Muertes = 7, Asistencias = 8, DanoCausado = 4100, DanoRecibido = 2600, ObjetivosCapturaros = 1, Curaciones = 600, ExperienciaObtenida = 950 },
                new Partida { IdPartida = 3, IdJugador = 1, FechaPartida = new DateTime(2025, 11, 3), Mapa = "Lost Temple", DuracionMin = 27, Puntuacion = 2750, Asesinatos = 13, Muertes = 6, Asistencias = 7, DanoCausado = 3800, DanoRecibido = 2300, ObjetivosCapturaros = 1, Curaciones = 550, ExperienciaObtenida = 920 },
                new Partida { IdPartida = 4, IdJugador = 1, FechaPartida = new DateTime(2025, 11, 4), Mapa = "Cyber Ruins", DuracionMin = 32, Puntuacion = 3150, Asesinatos = 16, Muertes = 4, Asistencias = 9, DanoCausado = 4500, DanoRecibido = 2100, ObjetivosCapturaros = 3, Curaciones = 700, ExperienciaObtenida = 980 },
                new Partida { IdPartida = 5, IdJugador = 1, FechaPartida = new DateTime(2025, 11, 5), Mapa = "Infernal Arena", DuracionMin = 29, Puntuacion = 3000, Asesinatos = 14, Muertes = 8, Asistencias = 10, DanoCausado = 4000, DanoRecibido = 2500, ObjetivosCapturaros = 2, Curaciones = 650, ExperienciaObtenida = 960 },

                // Jugador 2 - NovaStrike
                new Partida { IdPartida = 6, IdJugador = 2, FechaPartida = new DateTime(2025, 11, 1), Mapa = "Infernal Arena", DuracionMin = 29, Puntuacion = 3100, Asesinatos = 18, Muertes = 6, Asistencias = 10, DanoCausado = 4800, DanoRecibido = 2400, ObjetivosCapturaros = 3, Curaciones = 450, ExperienciaObtenida = 1020 },
                new Partida { IdPartida = 7, IdJugador = 2, FechaPartida = new DateTime(2025, 11, 3), Mapa = "Lost Temple", DuracionMin = 26, Puntuacion = 2750, Asesinatos = 10, Muertes = 4, Asistencias = 7, DanoCausado = 3700, DanoRecibido = 2000, ObjetivosCapturaros = 1, Curaciones = 550, ExperienciaObtenida = 870 },
                new Partida { IdPartida = 8, IdJugador = 2, FechaPartida = new DateTime(2025, 11, 4), Mapa = "Frozen City", DuracionMin = 34, Puntuacion = 3400, Asesinatos = 20, Muertes = 8, Asistencias = 9, DanoCausado = 5200, DanoRecibido = 2800, ObjetivosCapturaros = 2, Curaciones = 600, ExperienciaObtenida = 1100 },
                new Partida { IdPartida = 9, IdJugador = 2, FechaPartida = new DateTime(2025, 11, 5), Mapa = "Cyber Ruins", DuracionMin = 30, Puntuacion = 2950, Asesinatos = 13, Muertes = 7, Asistencias = 8, DanoCausado = 3900, DanoRecibido = 2600, ObjetivosCapturaros = 1, Curaciones = 500, ExperienciaObtenida = 950 },
                new Partida { IdPartida = 10, IdJugador = 2, FechaPartida = new DateTime(2025, 11, 6), Mapa = "Infernal Arena", DuracionMin = 31, Puntuacion = 3200, Asesinatos = 17, Muertes = 5, Asistencias = 11, DanoCausado = 4600, DanoRecibido = 2200, ObjetivosCapturaros = 4, Curaciones = 700, ExperienciaObtenida = 1080 },

                // Jugador 3 - LunaByte
                new Partida { IdPartida = 11, IdJugador = 3, FechaPartida = new DateTime(2025, 11, 2), Mapa = "Frozen City", DuracionMin = 33, Puntuacion = 2650, Asesinatos = 9, Muertes = 10, Asistencias = 12, DanoCausado = 3300, DanoRecibido = 3100, ObjetivosCapturaros = 0, Curaciones = 800, ExperienciaObtenida = 910 },
                new Partida { IdPartida = 12, IdJugador = 3, FechaPartida = new DateTime(2025, 11, 3), Mapa = "Lost Temple", DuracionMin = 25, Puntuacion = 2500, Asesinatos = 8, Muertes = 7, Asistencias = 9, DanoCausado = 3100, DanoRecibido = 2800, ObjetivosCapturaros = 1, Curaciones = 750, ExperienciaObtenida = 870 },
                new Partida { IdPartida = 13, IdJugador = 3, FechaPartida = new DateTime(2025, 11, 4), Mapa = "Cyber Ruins", DuracionMin = 28, Puntuacion = 2750, Asesinatos = 11, Muertes = 8, Asistencias = 13, DanoCausado = 3500, DanoRecibido = 3000, ObjetivosCapturaros = 2, Curaciones = 820, ExperienciaObtenida = 940 },
                new Partida { IdPartida = 14, IdJugador = 3, FechaPartida = new DateTime(2025, 11, 5), Mapa = "Infernal Arena", DuracionMin = 27, Puntuacion = 2850, Asesinatos = 10, Muertes = 6, Asistencias = 14, DanoCausado = 3400, DanoRecibido = 2600, ObjetivosCapturaros = 3, Curaciones = 900, ExperienciaObtenida = 970 },
                new Partida { IdPartida = 15, IdJugador = 3, FechaPartida = new DateTime(2025, 11, 6), Mapa = "Frozen City", DuracionMin = 29, Puntuacion = 2900, Asesinatos = 12, Muertes = 5, Asistencias = 10, DanoCausado = 3600, DanoRecibido = 2400, ObjetivosCapturaros = 2, Curaciones = 880, ExperienciaObtenida = 980 },

                // Jugador 4 - IronPulse
                new Partida { IdPartida = 16, IdJugador = 4, FechaPartida = new DateTime(2025, 11, 3), Mapa = "Infernal Arena", DuracionMin = 30, Puntuacion = 2980, Asesinatos = 14, Muertes = 5, Asistencias = 5, DanoCausado = 4200, DanoRecibido = 2100, ObjetivosCapturaros = 2, Curaciones = 500, ExperienciaObtenida = 950 },
                new Partida { IdPartida = 17, IdJugador = 4, FechaPartida = new DateTime(2025, 11, 4), Mapa = "Lost Temple", DuracionMin = 33, Puntuacion = 3200, Asesinatos = 16, Muertes = 8, Asistencias = 6, DanoCausado = 4400, DanoRecibido = 2600, ObjetivosCapturaros = 3, Curaciones = 480, ExperienciaObtenida = 990 },
                new Partida { IdPartida = 18, IdJugador = 4, FechaPartida = new DateTime(2025, 11, 5), Mapa = "Cyber Ruins", DuracionMin = 31, Puntuacion = 3100, Asesinatos = 13, Muertes = 7, Asistencias = 8, DanoCausado = 4000, DanoRecibido = 2500, ObjetivosCapturaros = 1, Curaciones = 520, ExperienciaObtenida = 960 },
                new Partida { IdPartida = 19, IdJugador = 4, FechaPartida = new DateTime(2025, 11, 6), Mapa = "Frozen City", DuracionMin = 29, Puntuacion = 3300, Asesinatos = 18, Muertes = 4, Asistencias = 9, DanoCausado = 4700, DanoRecibido = 2100, ObjetivosCapturaros = 2, Curaciones = 600, ExperienciaObtenida = 1020 },
                new Partida { IdPartida = 20, IdJugador = 4, FechaPartida = new DateTime(2025, 11, 7), Mapa = "Infernal Arena", DuracionMin = 28, Puntuacion = 3450, Asesinatos = 19, Muertes = 3, Asistencias = 10, DanoCausado = 4900, DanoRecibido = 2000, ObjetivosCapturaros = 3, Curaciones = 650, ExperienciaObtenida = 1080 }
            );
        }
    }
}
