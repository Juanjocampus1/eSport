using Microsoft.AspNetCore.Mvc;
using eSports.Models;
using eSports.Services.Interfaces;
using System.Diagnostics;

namespace eSports.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IReporteService _reporteService;

        public HomeController(ILogger<HomeController> logger, IReporteService reporteService)
        {
            _logger = logger;
            _reporteService = reporteService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Top5 = await _reporteService.GetTop5JugadoresAsync();
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
