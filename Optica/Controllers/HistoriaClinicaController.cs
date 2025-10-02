using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using optica.Models;
using System.Linq;
using System.Threading.Tasks;

namespace optica.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class HistoriaClinicaController : Controller
    {
        private readonly OpticaContext _context;

        public HistoriaClinicaController(OpticaContext context)
        {
            _context = context;
        }

        // Mostrar solo historias activas
        public async Task<IActionResult> Index()
        {
            var historias = await _context.HistoriaClinica
                .Where(h => h.Activo)
                .AsNoTracking()
                .ToListAsync();

            return View(historias);
        }

        // Ver historias inactivas
        public async Task<IActionResult> Inactivos()
        {
            var historias = await _context.HistoriaClinica
                .Where(h => !h.Activo)
                .AsNoTracking()
                .ToListAsync();

            return View("Index", historias);
        }

        // Crear
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HistoriaClinica historiaClinica)
        {
            if (ModelState.IsValid)
            {
                _context.Add(historiaClinica);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(historiaClinica);
        }

        // Editar
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var historia = await _context.HistoriaClinica.FindAsync(id);
            if (historia == null) return NotFound();

            return View(historia);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HistoriaClinica historiaClinica)
        {
            if (id != historiaClinica.IdHistoriaClinica) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(historiaClinica);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.HistoriaClinica.Any(h => h.IdHistoriaClinica == id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(historiaClinica);
        }

        // Inactivar en lugar de eliminar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var historia = await _context.HistoriaClinica.FindAsync(id);
            if (historia == null) return NotFound();

            historia.Activo = false;
            _context.Update(historia);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var historia = await _context.HistoriaClinica.FindAsync(id);
            if (historia == null) return NotFound();

            historia.Activo = true;
            _context.Update(historia);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Inactivos));
        }
    }
}
