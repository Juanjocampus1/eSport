# ??? Documentación de Arquitectura - Torneo eSports

## Índice
1. [Arquitectura General](#arquitectura-general)
2. [Capa de Entidades](#capa-de-entidades)
3. [Capa de DTOs](#capa-de-dtos)
4. [Capa de Repositorios](#capa-de-repositorios)
5. [Capa de Servicios](#capa-de-servicios)
6. [Capa de Controladores](#capa-de-controladores)
7. [Flujo de Datos](#flujo-de-datos)

---

## Arquitectura General

```
???????????????????????????????????????????????????????????????
?                        Presentation Layer                    ?
?  ????????????????  ????????????????  ????????????????      ?
?  ? Views (Razor)?  ? Controllers  ?  ?   DTOs       ?      ?
?  ????????????????  ????????????????  ????????????????      ?
???????????????????????????????????????????????????????????????
                            ?
                            ?
???????????????????????????????????????????????????????????????
?                      Business Logic Layer                    ?
?  ????????????????  ????????????????  ????????????????      ?
?  ?   Services   ?  ?  Validators  ?  ?   Mappers    ?      ?
?  ????????????????  ????????????????  ????????????????      ?
???????????????????????????????????????????????????????????????
                            ?
                            ?
???????????????????????????????????????????????????????????????
?                      Data Access Layer                       ?
?  ????????????????  ????????????????  ????????????????      ?
?  ? Repositories ?  ?   DbContext  ?  ?   Entities   ?      ?
?  ????????????????  ????????????????  ????????????????      ?
???????????????????????????????????????????????????????????????
                            ?
                            ?
???????????????????????????????????????????????????????????????
?                      Database (MySQL)                        ?
?  ????????????????  ????????????????                         ?
?  ?   jugador    ?  ?   partida    ?                         ?
?  ????????????????  ????????????????                         ?
???????????????????????????????????????????????????????????????
```

---

## Capa de Entidades

### Jugador Entity
**Archivo**: `Entities/Jugador.cs`

**Propósito**: Representa un jugador en el sistema.

**Propiedades**:
```csharp
- IdJugador: int (PK)
- Nickname: string (Required, Max 50)
- Equipo: string (Max 50, Nullable)
- Pais: string (Max 50, Nullable)
- Edad: int? (Nullable)
- Nivel: int? (1-100, Nullable)
- Victorias: int (Default 0)
- Derrotas: int (Default 0)
- Partidas: ICollection<Partida> (Navigation)
```

**Relaciones**:
- Uno a Muchos con `Partida`

### Partida Entity
**Archivo**: `Entities/Partida.cs`

**Propósito**: Representa una partida jugada.

**Propiedades**:
```csharp
- IdPartida: int (PK)
- IdJugador: int (FK, Required)
- FechaPartida: DateTime (Required)
- Mapa: string (Max 50, Nullable)
- DuracionMin: int? (Nullable)
- Puntuacion: int? (Nullable)
- Asesinatos: int? (Nullable)
- Muertes: int? (Nullable)
- Asistencias: int? (Nullable)
- DanoCausado: int? (Nullable)
- DanoRecibido: int? (Nullable)
- ObjetivosCapturaros: int? (Nullable)
- Curaciones: int? (Nullable)
- ExperienciaObtenida: int? (Nullable)
- Jugador: Jugador (Navigation)
```

**Relaciones**:
- Muchos a Uno con `Jugador`

---

## Capa de DTOs

### JugadorDto
**Archivo**: `DTOs/JugadorDto.cs`

**Propósito**: Transferir datos de jugador entre capas.

**Validaciones**:
- Nickname: Required, MaxLength(50)
- Equipo: MaxLength(50)
- Pais: MaxLength(50)
- Edad: Range(1, 120)
- Nivel: Range(1, 100)

### PartidaDto
**Archivo**: `DTOs/PartidaDto.cs`

**Propósito**: Transferir datos de partida.

**Validaciones**:
- IdJugador: Required
- FechaPartida: Required
- Mapa: MaxLength(50)
- DuracionMin: Range(1, 300)
- Todas las estadísticas: Range(0, int.MaxValue)

### DTOs de Reportes
**Archivo**: `DTOs/ReporteDtos.cs`

**DTOs Incluidos**:
1. **EstadisticasJugadorDto**: Estadísticas completas del jugador
2. **ComparativaDanoDto**: Comparación de daño
3. **Top5JugadorDto**: Ranking de jugadores

---

## Capa de Repositorios

### IRepository<T>
**Archivo**: `Repositories/Interfaces/IRepository.cs`

**Métodos Genéricos**:
```csharp
Task<IEnumerable<T>> GetAllAsync()
Task<T?> GetByIdAsync(int id)
Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
Task<T> AddAsync(T entity)
Task UpdateAsync(T entity)
Task DeleteAsync(int id)
Task<bool> ExistsAsync(int id)
Task<int> CountAsync()
```

### IJugadorRepository
**Archivo**: `Repositories/Interfaces/IJugadorRepository.cs`

**Métodos Específicos**:
```csharp
Task<IEnumerable<Jugador>> GetJugadoresConPartidasAsync()
Task<Jugador?> GetJugadorConPartidasAsync(int id)
Task<IEnumerable<Jugador>> GetJugadoresPorEquipoAsync(string equipo)
Task<IEnumerable<Jugador>> GetJugadoresPorPaisAsync(string pais)
```

### IPartidaRepository
**Archivo**: `Repositories/Interfaces/IPartidaRepository.cs`

**Métodos Específicos**:
```csharp
Task<IEnumerable<Partida>> GetPartidasConJugadorAsync()
Task<Partida?> GetPartidaConJugadorAsync(int id)
Task<IEnumerable<Partida>> GetPartidasPorJugadorAsync(int idJugador)
Task<IEnumerable<Partida>> GetPartidasPorMapaAsync(string mapa)
Task<IEnumerable<Partida>> GetPartidasPorFechaAsync(DateTime fecha)
```

---

## Capa de Servicios

### IJugadorService
**Archivo**: `Services/Interfaces/IJugadorService.cs`

**Responsabilidades**:
- CRUD de jugadores
- Validación de datos
- Mapeo Entity ? DTO

**Métodos**:
```csharp
Task<IEnumerable<JugadorDto>> GetAllJugadoresAsync()
Task<JugadorDto?> GetJugadorByIdAsync(int id)
Task<JugadorDto> CreateJugadorAsync(JugadorDto jugadorDto)
Task UpdateJugadorAsync(int id, JugadorDto jugadorDto)
Task DeleteJugadorAsync(int id)
Task<bool> ExistsJugadorAsync(int id)
```

### IPartidaService
**Archivo**: `Services/Interfaces/IPartidaService.cs`

**Responsabilidades**:
- CRUD de partidas
- Validación de datos
- Mapeo Entity ? DTO

**Métodos**:
```csharp
Task<IEnumerable<PartidaDto>> GetAllPartidasAsync()
Task<PartidaDto?> GetPartidaByIdAsync(int id)
Task<IEnumerable<PartidaDto>> GetPartidasPorJugadorAsync(int idJugador)
Task<PartidaDto> CreatePartidaAsync(PartidaDto partidaDto)
Task UpdatePartidaAsync(int id, PartidaDto partidaDto)
Task DeletePartidaAsync(int id)
Task<bool> ExistsPartidaAsync(int id)
```

### IReporteService
**Archivo**: `Services/Interfaces/IReporteService.cs`

**Responsabilidades**:
- Generación de estadísticas
- Cálculos complejos (KDA, ratios, promedios)
- Agregación de datos

**Métodos**:
```csharp
Task<IEnumerable<EstadisticasJugadorDto>> GetEstadisticasJugadoresAsync()
Task<EstadisticasJugadorDto?> GetEstadisticasJugadorAsync(int idJugador)
Task<IEnumerable<ComparativaDanoDto>> GetComparativaDanoAsync()
Task<IEnumerable<Top5JugadorDto>> GetTop5JugadoresAsync()
Task<Dictionary<string, int>> GetPartidasPorMapaAsync()
Task<Dictionary<string, double>> GetPromediosPorMapaAsync()
```

**Cálculos Implementados**:
1. **KDA Ratio**: `(Asesinatos + Asistencias) / Muertes`
2. **Ratio de Daño**: `Daño Causado / Daño Recibido`
3. **Win Rate**: `Victorias / (Victorias + Derrotas) * 100`
4. **Promedios**: Media aritmética de todas las estadísticas

---

## Capa de Controladores

### HomeController
**Ruta Base**: `/`

**Acciones**:
- `Index`: Página principal con Top 5
- `Privacy`: Página de privacidad
- `Error`: Manejo de errores

### JugadoresController
**Ruta Base**: `/Jugadores`

**Acciones**:
```csharp
GET  /Jugadores          ? Index()
GET  /Jugadores/Details/5 ? Details(int id)
GET  /Jugadores/Create    ? Create()
POST /Jugadores/Create    ? Create(JugadorDto)
GET  /Jugadores/Edit/5    ? Edit(int id)
POST /Jugadores/Edit/5    ? Edit(int id, JugadorDto)
GET  /Jugadores/Delete/5  ? Delete(int id)
POST /Jugadores/Delete/5  ? DeleteConfirmed(int id)
```

### PartidasController
**Ruta Base**: `/Partidas`

**Acciones**:
```csharp
GET  /Partidas           ? Index()
GET  /Partidas/Details/5  ? Details(int id)
GET  /Partidas/Create     ? Create()
POST /Partidas/Create     ? Create(PartidaDto)
GET  /Partidas/Edit/5     ? Edit(int id)
POST /Partidas/Edit/5     ? Edit(int id, PartidaDto)
GET  /Partidas/Delete/5   ? Delete(int id)
POST /Partidas/Delete/5   ? DeleteConfirmed(int id)
```

### ReportesController
**Ruta Base**: `/Reportes`

**Acciones**:
```csharp
GET /Reportes/Dashboard              ? Dashboard()
GET /Reportes/EstadisticasJugadores  ? EstadisticasJugadores()
GET /Reportes/EstadisticasJugador/5  ? EstadisticasJugador(int id)
GET /Reportes/ComparativaDano        ? ComparativaDano()
GET /Reportes/Top5Jugadores          ? Top5Jugadores()
```

---

## Flujo de Datos

### Ejemplo: Crear un Nuevo Jugador

```
1. Usuario completa formulario en Vista
   ?
2. POST a JugadoresController.Create(JugadorDto)
   ?
3. Controller valida ModelState
   ?
4. Controller llama a IJugadorService.CreateJugadorAsync(dto)
   ?
5. Service mapea DTO ? Entity
   ?
6. Service llama a IJugadorRepository.AddAsync(entity)
   ?
7. Repository guarda en DbContext
   ?
8. EF Core ejecuta INSERT en MySQL
   ?
9. Repository retorna Entity con ID generado
   ?
10. Service mapea Entity ? DTO
   ?
11. Controller redirecciona a Index con mensaje de éxito
   ?
12. Vista muestra mensaje TempData["SuccessMessage"]
```

### Ejemplo: Obtener Estadísticas

```
1. Usuario navega a /Reportes/EstadisticasJugadores
   ?
2. GET a ReportesController.EstadisticasJugadores()
   ?
3. Controller llama a IReporteService.GetEstadisticasJugadoresAsync()
   ?
4. Service obtiene jugadores con partidas desde IJugadorRepository
   ?
5. Repository ejecuta query con Include(j => j.Partidas)
   ?
6. EF Core hace JOIN entre jugador y partida
   ?
7. Service calcula estadísticas (promedios, ratios, etc.)
   ?
8. Service retorna List<EstadisticasJugadorDto>
   ?
9. Controller pasa modelo a Vista
   ?
10. Vista renderiza tabla con estadísticas
```

---

## Inyección de Dependencias

### Configuración en Program.cs

```csharp
// DbContext
builder.Services.AddDbContext<TorneoEsportsContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Repositories
builder.Services.AddScoped<IJugadorRepository, JugadorRepository>();
builder.Services.AddScoped<IPartidaRepository, PartidaRepository>();

// Services
builder.Services.AddScoped<IJugadorService, JugadorService>();
builder.Services.AddScoped<IPartidaService, PartidaService>();
builder.Services.AddScoped<IReporteService, ReporteService>();
```

### Ciclo de Vida: Scoped
- Se crea una instancia por petición HTTP
- Ideal para repositorios y servicios que usan DbContext
- El DbContext se comparte en toda la petición

---

## Consideraciones de Rendimiento

### Optimizaciones Implementadas

1. **Eager Loading**: `Include()` para evitar N+1 queries
2. **Proyecciones**: Select solo campos necesarios
3. **Async/Await**: Operaciones asíncronas en toda la aplicación
4. **Repository Pattern**: Caché potencial en capa de repositorio

### Queries Más Costosas

1. **GetEstadisticasJugadoresAsync()**: JOIN + cálculos agregados
2. **GetJugadoresConPartidasAsync()**: Carga todas las partidas
3. **Dashboard**: Múltiples queries simultáneas

### Mejoras Futuras

- [ ] Implementar caché con IMemoryCache
- [ ] Paginación en listados grandes
- [ ] Lazy loading opcional
- [ ] Stored procedures para reportes complejos

---

## Manejo de Errores

### Excepciones Manejadas

1. **KeyNotFoundException**: Entidad no encontrada
   - Lanzada por Services
   - Capturada por Controllers
   - Retorna NotFound() (404)

2. **ValidationException**: Datos inválidos
   - ModelState.IsValid en Controllers
   - Data Annotations en DTOs

3. **DbUpdateException**: Errores de BD
   - Violación de FK, constraints, etc.
   - Logs en Program.cs

### Validaciones

**Nivel 1 - Cliente (JavaScript)**
- HTML5 validation attributes
- jQuery Validation (future)

**Nivel 2 - DTO (Data Annotations)**
```csharp
[Required(ErrorMessage = "...")]
[StringLength(50, ErrorMessage = "...")]
[Range(1, 100, ErrorMessage = "...")]
```

**Nivel 3 - Service (Business Logic)**
- Validaciones complejas
- Reglas de negocio

**Nivel 4 - Database (Constraints)**
- NOT NULL, UNIQUE, FK, CHECK

---

## Testing (Futuro)

### Tests Unitarios Recomendados

```csharp
// Services
JugadorServiceTests
- CreateJugador_WithValidData_ReturnsJugadorDto()
- UpdateJugador_WithInvalidId_ThrowsKeyNotFoundException()

// Repositories
JugadorRepositoryTests
- GetJugadorConPartidas_WithValidId_ReturnsJugadorWithPartidas()
- AddJugador_WithValidEntity_SavesSuccessfully()

// Controllers
JugadoresControllerTests
- Index_ReturnsViewWithListOfJugadores()
- Create_WithInvalidModel_ReturnsViewWithErrors()
```

### Frameworks Sugeridos
- xUnit / NUnit
- Moq (mocking)
- FluentAssertions
- EF Core InMemory (testing)

---

## Seguridad

### Implementaciones Actuales

1. **Anti-Forgery Tokens**: `@Html.AntiForgeryToken()` en formularios
2. **Input Validation**: Data Annotations
3. **Parameterized Queries**: EF Core previene SQL Injection
4. **HTTPS**: Configurado por defecto en Program.cs

### Mejoras Futuras

- [ ] Autenticación con ASP.NET Core Identity
- [ ] Autorización basada en roles
- [ ] Rate limiting
- [ ] CORS policies
- [ ] Sanitización adicional de inputs

---

**Última actualización**: 2025
**Versión de Arquitectura**: 1.0
