using Microsoft.AspNetCore.Mvc;
using eSports.Services.Interfaces;

namespace eSports.Controllers
{
    public class ReportesController : Controller
    {
        private readonly IReporteService _reporteService;
        private readonly IJugadorService _jugadorService;

        public ReportesController(IReporteService reporteService, IJugadorService jugadorService)
        {
            _reporteService = reporteService;
            _jugadorService = jugadorService;
        }

        // GET: Reportes/EstadisticasJugadores
        public async Task<IActionResult> EstadisticasJugadores()
        {
            var estadisticas = await _reporteService.GetEstadisticasJugadoresAsync();
            return View(estadisticas);
        }

        // GET: Reportes/EstadisticasJugador/5
        public async Task<IActionResult> EstadisticasJugador(int? id)
        {
            if (id == null)
                return NotFound();

            var estadisticas = await _reporteService.GetEstadisticasJugadorAsync(id.Value);
            if (estadisticas == null)
                return NotFound();

            return View(estadisticas);
        }

        // GET: Reportes/ComparativaDano
        public async Task<IActionResult> ComparativaDano()
        {
            var comparativa = await _reporteService.GetComparativaDanoAsync();
            return View(comparativa);
        }

        // GET: Reportes/Top5Jugadores
        public async Task<IActionResult> Top5Jugadores()
        {
            var top5 = await _reporteService.GetTop5JugadoresAsync();
            return View(top5);
        }

        // GET: Reportes/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.PartidasPorMapa = await _reporteService.GetPartidasPorMapaAsync();
            ViewBag.PromediosPorMapa = await _reporteService.GetPromediosPorMapaAsync();
            ViewBag.Top5 = await _reporteService.GetTop5JugadoresAsync();
            ViewBag.Estadisticas = await _reporteService.GetEstadisticasJugadoresAsync();
            
            return View();
        }
    }
}
