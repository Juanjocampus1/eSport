using Microsoft.AspNetCore.Mvc;
using eSports.DTOs;
using eSports.Services.Interfaces;

namespace eSports.Controllers
{
    public class JugadoresController : Controller
    {
        private readonly IJugadorService _jugadorService;

        public JugadoresController(IJugadorService jugadorService)
        {
            _jugadorService = jugadorService;
        }

        // GET: Jugadores
        public async Task<IActionResult> Index()
        {
            var jugadores = await _jugadorService.GetAllJugadoresAsync();
            return View(jugadores);
        }

        // GET: Jugadores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var jugador = await _jugadorService.GetJugadorByIdAsync(id.Value);
            if (jugador == null)
                return NotFound();

            return View(jugador);
        }

        // GET: Jugadores/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Jugadores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nickname,Equipo,Pais,Edad,Nivel,Victorias,Derrotas")] JugadorDto jugadorDto)
        {
            if (ModelState.IsValid)
            {
                await _jugadorService.CreateJugadorAsync(jugadorDto);
                TempData["SuccessMessage"] = "Jugador creado exitosamente";
                return RedirectToAction(nameof(Index));
            }
            return View(jugadorDto);
        }

        // GET: Jugadores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var jugador = await _jugadorService.GetJugadorByIdAsync(id.Value);
            if (jugador == null)
                return NotFound();

            return View(jugador);
        }

        // POST: Jugadores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdJugador,Nickname,Equipo,Pais,Edad,Nivel,Victorias,Derrotas")] JugadorDto jugadorDto)
        {
            if (id != jugadorDto.IdJugador)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _jugadorService.UpdateJugadorAsync(id, jugadorDto);
                    TempData["SuccessMessage"] = "Jugador actualizado exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
            }
            return View(jugadorDto);
        }

        // GET: Jugadores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var jugador = await _jugadorService.GetJugadorByIdAsync(id.Value);
            if (jugador == null)
                return NotFound();

            return View(jugador);
        }

        // POST: Jugadores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _jugadorService.DeleteJugadorAsync(id);
            TempData["SuccessMessage"] = "Jugador eliminado exitosamente";
            return RedirectToAction(nameof(Index));
        }
    }
}
