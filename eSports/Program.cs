using Microsoft.EntityFrameworkCore;
using eSports.Data;
using eSports.Repositories.Interfaces;
using eSports.Repositories.Implementations;
using eSports.Services.Interfaces;
using eSports.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

// Configurar cadena de conexión para MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Server=localhost;Port=3306;Database=torneo_esports;User=root;Password=curso;";

// Configurar DbContext con Pomelo MySQL
builder.Services.AddDbContext<TorneoEsportsContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Registrar Repositorios
builder.Services.AddScoped<IJugadorRepository, JugadorRepository>();
builder.Services.AddScoped<IPartidaRepository, PartidaRepository>();

// Registrar Servicios
builder.Services.AddScoped<IJugadorService, JugadorService>();
builder.Services.AddScoped<IPartidaService, PartidaService>();
builder.Services.AddScoped<IReporteService, ReporteService>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Inicializar base de datos
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<TorneoEsportsContext>();
        
        // Eliminar y recrear la base de datos en cada ejecución
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();
        
        Console.WriteLine("Base de datos creada exitosamente con datos de prueba.");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error al crear la base de datos.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
