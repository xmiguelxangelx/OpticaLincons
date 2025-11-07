using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using optica.Models;

namespace optica.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class PersonasController : Controller
    {
        private readonly OpticaContext _context;

        public PersonasController(OpticaContext context)
        {
            _context = context;
        }

        // ✅ LISTAR SOLO ACTIVAS
        public async Task<IActionResult> Index()
        {
            var personasActivas = await _context.Persona
                .Where(p => p.Activo)   // 👈 Filtra solo activas
                .AsNoTracking()
                .ToListAsync();

            return View(personasActivas);
        }

        // ✅ LISTAR SOLO INACTIVAS
        public async Task<IActionResult> Inactivos()
        {
            var personasInactivas = await _context.Persona
                .Where(p => !p.Activo)   // 👈 Filtra solo inactivas
                .AsNoTracking()
                .ToListAsync();

            return View(personasInactivas);
        }

        // ✅ DETALLES
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null) return NotFound();

            var persona = await _context.Persona
                .FirstOrDefaultAsync(m => m.IdPersona == id);
            if (persona == null) return NotFound();

            return View(persona);
        }

        // ✅ CREAR
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Persona persona)
        {
            if (ModelState.IsValid)
            {
                _context.Add(persona);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(persona);
        }

        // ✅ EDITAR
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null) return NotFound();

            var persona = await _context.Persona.FindAsync(id);
            if (persona == null) return NotFound();

            return View(persona);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, Persona persona)
        {
            if (id != persona.IdPersona) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(persona);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Persona.Any(e => e.IdPersona == id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(persona);
        }

        // ✅ INACTIVAR (GET)
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null) return NotFound();

            var persona = await _context.Persona
                .FirstOrDefaultAsync(m => m.IdPersona == id);
            if (persona == null) return NotFound();

            return View(persona);
        }

        // ✅ INACTIVAR (POST)
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var persona = await _context.Persona.FindAsync(id);
            if (persona != null)
            {
                persona.Activo = false; // 👈 Inactivar en lugar de eliminar
                _context.Update(persona);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // ✅ REACTIVAR
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivar(long id)
        {
            var persona = await _context.Persona.FindAsync(id);
            if (persona != null)
            {
                persona.Activo = true;
                _context.Update(persona);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Inactivos));
        }

    }
}
