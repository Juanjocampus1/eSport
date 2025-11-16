# ?? Sistema de Gestión de Torneos eSports

## ?? Descripción

Sistema completo de gestión de torneos de eSports desarrollado con **ASP.NET Core MVC 8.0**, **Entity Framework Core** y **MySQL**. Incluye una interfaz moderna desarrollada con **Tailwind CSS** y arquitectura modular con separación de responsabilidades.

## ? Características Principales

### ?? Funcionalidades Core
- **CRUD Completo de Jugadores**: Crear, leer, actualizar y eliminar jugadores
- **CRUD Completo de Partidas**: Gestión completa de partidas con estadísticas detalladas
- **Sistema de Reportes Avanzados**:
  - Dashboard interactivo con métricas en tiempo real
  - Estadísticas detalladas por jugador
  - Top 5 jugadores por puntuación
  - Comparativa de daño causado vs recibido
  - Análisis por mapas
  - Ratios KDA (Kill/Death/Assist)

### ??? Arquitectura

El proyecto sigue una arquitectura en capas con separación de responsabilidades:

```
eSports/
??? Entities/           # Modelos de dominio
?   ??? Jugador.cs
?   ??? Partida.cs
??? DTOs/              # Objetos de transferencia de datos
?   ??? JugadorDto.cs
?   ??? PartidaDto.cs
?   ??? ReporteDtos.cs
??? Data/              # Contexto de base de datos
?   ??? TorneoEsportsContext.cs
??? Repositories/      # Capa de acceso a datos
?   ??? Interfaces/
?   ?   ??? IRepository.cs
?   ?   ??? IJugadorRepository.cs
?   ?   ??? IPartidaRepository.cs
?   ??? Implementations/
?       ??? Repository.cs
?       ??? JugadorRepository.cs
?       ??? PartidaRepository.cs
??? Services/          # Lógica de negocio
?   ??? Interfaces/
?   ?   ??? IJugadorService.cs
?   ?   ??? IPartidaService.cs
?   ?   ??? IReporteService.cs
?   ??? Implementations/
?       ??? JugadorService.cs
?       ??? PartidaService.cs
?       ??? ReporteService.cs
??? Controllers/       # Controladores MVC
?   ??? HomeController.cs
?   ??? JugadoresController.cs
?   ??? PartidasController.cs
?   ??? ReportesController.cs
??? Views/            # Vistas Razor
    ??? Home/
    ??? Jugadores/
    ??? Partidas/
    ??? Reportes/
```

## ??? Tecnologías Utilizadas

- **Framework**: ASP.NET Core 8.0 MVC
- **ORM**: Entity Framework Core 8.0
- **Base de Datos**: MySQL (Pomelo.EntityFrameworkCore.MySql 8.0.2)
- **Frontend**: Tailwind CSS + Bootstrap Icons
- **Validación**: Data Annotations
- **Inyección de Dependencias**: ASP.NET Core DI Container

## ?? Requisitos Previos

- .NET 8.0 SDK
- MySQL Server 8.0 o superior
- Visual Studio 2022 o Visual Studio Code
- Git (opcional)

## ?? Configuración

### 1. Clonar el Repositorio
```bash
git clone <url-del-repositorio>
cd eSports
```

### 2. Configurar la Cadena de Conexión

Edita `appsettings.json` con tus credenciales de MySQL:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=torneo_esports;User=root;Password=tu_password;"
  }
}
```

### 3. Restaurar Paquetes NuGet
```bash
dotnet restore
```

### 4. Ejecutar la Aplicación
```bash
dotnet run
```

La aplicación estará disponible en `https://localhost:7xxx` o `http://localhost:5xxx`

## ??? Base de Datos

### Características

- **Creación Automática**: La base de datos se crea automáticamente al iniciar la aplicación
- **Seed Data**: Se incluyen datos de prueba (4 jugadores y 20 partidas)
- **Destrucción Automática**: La base de datos se elimina al cerrar la aplicación (configuración de desarrollo)

### Esquema

**Tabla: jugador**
- id_jugador (PK, AUTO_INCREMENT)
- nickname (VARCHAR(50), NOT NULL)
- equipo (VARCHAR(50))
- pais (VARCHAR(50))
- edad (INT)
- nivel (INT, 1-100)
- victorias (INT, DEFAULT 0)
- derrotas (INT, DEFAULT 0)

**Tabla: partida**
- id_partida (PK, AUTO_INCREMENT)
- id_jugador (FK, NOT NULL)
- fecha_partida (DATE, NOT NULL)
- mapa (VARCHAR(50))
- duracion_min (INT)
- puntuacion (INT)
- asesinatos (INT)
- muertes (INT)
- asistencias (INT)
- dano_causado (INT)
- dano_recibido (INT)
- objetivos_capturados (INT)
- curaciones (INT)
- experiencia_obtenida (INT)

## ?? Reportes Disponibles

### 1. Dashboard
Panel principal con:
- Métricas generales (total jugadores, partidas, puntuación)
- Top 5 jugadores
- Gráficos de partidas por mapa
- Promedios por mapa
- Tabla resumen de estadísticas

### 2. Estadísticas de Jugadores
- Promedios de asesinatos, muertes y asistencias
- Promedio de daño causado y recibido
- Puntuación total y promedio
- Ratio KDA
- Ratio de efectividad de daño

### 3. Top 5 Jugadores
- Ranking de jugadores por puntuación total
- Visualización con medallas (oro, plata, bronce)
- Estadísticas resumidas de cada jugador

### 4. Comparativa de Daño
- Análisis de daño causado vs daño recibido
- Ratios de efectividad
- Identificación de jugadores más eficientes

## ?? Diseño UI/UX

### Características de Diseño

- **Tema Oscuro**: Interfaz moderna con modo oscuro
- **Glassmorphism**: Efectos de vidrio esmerilado (glass effect)
- **Gradientes**: Uso extensivo de gradientes de color
- **Animaciones**: Transiciones suaves y efectos hover
- **Responsive**: Diseño adaptable a diferentes tamaños de pantalla
- **Iconografía**: Bootstrap Icons para una mejor experiencia visual

### Paleta de Colores

- **Principal**: Gradiente púrpura (#667eea ? #764ba2)
- **Secundario**: Gradiente rosa (#f093fb ? #f5576c)
- **Éxito**: Gradiente azul-cyan (#4facfe ? #00f2fe)
- **Fondo**: Gradiente oscuro (#1a1a2e ? #16213e ? #0f3460)

## ?? Patrones Implementados

1. **Repository Pattern**: Abstracción de la capa de datos
2. **Service Layer Pattern**: Lógica de negocio separada
3. **Dependency Injection**: Inyección de dependencias nativa de ASP.NET Core
4. **DTO Pattern**: Objetos de transferencia para desacoplar capas
5. **Generic Repository**: Repositorio genérico para operaciones CRUD comunes

## ?? Datos de Prueba

El sistema incluye los siguientes jugadores de prueba:

1. **ShadowWolf** - Team Eclipse (España) - Nivel 87
2. **NovaStrike** - Red Dragons (México) - Nivel 92
3. **LunaByte** - Sky Hunters (Argentina) - Nivel 75
4. **IronPulse** - Blue Titans (Chile) - Nivel 81

Cada jugador tiene entre 5 partidas registradas con estadísticas variadas.

## ?? Funcionalidades Futuras

- [ ] Sistema de autenticación y autorización
- [ ] API REST para integración externa
- [ ] Filtros avanzados en reportes
- [ ] Exportación de reportes a PDF/Excel
- [ ] Sistema de notificaciones en tiempo real
- [ ] Gráficos interactivos con Chart.js
- [ ] Modo claro/oscuro configurable
- [ ] Multi-idioma (i18n)

## ????? Desarrollo

### Comandos Útiles

```bash
# Compilar el proyecto
dotnet build

# Ejecutar en modo desarrollo
dotnet run

# Limpiar compilación
dotnet clean

# Restaurar dependencias
dotnet restore
```

## ?? Licencia

Este proyecto es de código abierto y está disponible bajo la licencia MIT.

## ?? Contribuciones

Las contribuciones son bienvenidas. Por favor:

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## ?? Contacto

Para preguntas o sugerencias, por favor abre un issue en el repositorio.

---

**Desarrollado con ?? usando ASP.NET Core MVC y Tailwind CSS**
