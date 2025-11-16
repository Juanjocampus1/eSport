using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using eSports.DTOs;
using eSports.Services.Interfaces;

namespace eSports.Controllers
{
    public class PartidasController : Controller
    {
        private readonly IPartidaService _partidaService;
        private readonly IJugadorService _jugadorService;

        public PartidasController(IPartidaService partidaService, IJugadorService jugadorService)
        {
            _partidaService = partidaService;
            _jugadorService = jugadorService;
        }

        // GET: Partidas
        public async Task<IActionResult> Index()
        {
            var partidas = await _partidaService.GetAllPartidasAsync();
            return View(partidas);
        }

        // GET: Partidas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var partida = await _partidaService.GetPartidaByIdAsync(id.Value);
            if (partida == null)
                return NotFound();

            return View(partida);
        }

        // GET: Partidas/Create
        public async Task<IActionResult> Create()
        {
            await LoadJugadoresSelectList();
            return View(new PartidaDto { FechaPartida = DateTime.Now });
        }

        // POST: Partidas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdJugador,FechaPartida,Mapa,DuracionMin,Puntuacion,Asesinatos,Muertes,Asistencias,DanoCausado,DanoRecibido,ObjetivosCapturaros,Curaciones,ExperienciaObtenida")] PartidaDto partidaDto)
        {
            if (ModelState.IsValid)
            {
                await _partidaService.CreatePartidaAsync(partidaDto);
                TempData["SuccessMessage"] = "Partida creada exitosamente";
                return RedirectToAction(nameof(Index));
            }
            
            await LoadJugadoresSelectList(partidaDto.IdJugador);
            return View(partidaDto);
        }

        // GET: Partidas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var partida = await _partidaService.GetPartidaByIdAsync(id.Value);
            if (partida == null)
                return NotFound();

            await LoadJugadoresSelectList(partida.IdJugador);
            return View(partida);
        }

        // POST: Partidas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdPartida,IdJugador,FechaPartida,Mapa,DuracionMin,Puntuacion,Asesinatos,Muertes,Asistencias,DanoCausado,DanoRecibido,ObjetivosCapturaros,Curaciones,ExperienciaObtenida")] PartidaDto partidaDto)
        {
            if (id != partidaDto.IdPartida)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _partidaService.UpdatePartidaAsync(id, partidaDto);
                    TempData["SuccessMessage"] = "Partida actualizada exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
            }
            
            await LoadJugadoresSelectList(partidaDto.IdJugador);
            return View(partidaDto);
        }

        // GET: Partidas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var partida = await _partidaService.GetPartidaByIdAsync(id.Value);
            if (partida == null)
                return NotFound();

            return View(partida);
        }

        // POST: Partidas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _partidaService.DeletePartidaAsync(id);
            TempData["SuccessMessage"] = "Partida eliminada exitosamente";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadJugadoresSelectList(int? selectedJugadorId = null)
        {
            var jugadores = await _jugadorService.GetAllJugadoresAsync();
            ViewBag.Jugadores = new SelectList(jugadores, "IdJugador", "Nickname", selectedJugadorId);
        }
    }
}
