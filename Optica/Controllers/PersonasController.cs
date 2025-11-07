using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Optica.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Optica.Controllers
{
    public class PersonasController : Controller
    {
        private readonly OpticaContext _context;

        public PersonasController(OpticaContext context)
        {
            _context = context;
        }

        // GET: Personas (Activos/Inactivos)
        public async Task<IActionResult> Index(bool mostrarInactivos = false)
        {
            var personas = await _context.Personas
                .Where(p => mostrarInactivos ? !p.Activo : p.Activo)
                .AsNoTracking()
                .ToListAsync();

            ViewData["MostrarInactivos"] = mostrarInactivos;
            return View(personas);
        }

        // GET: Personas/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null) return NotFound();

            var persona = await _context.Personas
                .FirstOrDefaultAsync(m => m.IdPersona == id);
            if (persona == null) return NotFound();

            return View(persona);
        }

        // GET: Personas/Create
        public IActionResult Create()
        {
            ViewBag.TiposDocumento = new[] { "CC", "TI", "CE" };
            ViewBag.Roles = new[] { "Administrador", "Empleado", "Optometra", "Cliente" };
            return View();
        }

        // POST: Personas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdPersona,TipoDocumento,Documento,PrimerNombre,SegundoNombre,PrimerApellido,SegundoApellido,Correo,Clave,Telefono,Direccion,FechaNacimiento,Activo,Rol")] Persona persona)
        {
            if (ModelState.IsValid)
            {
                _context.Add(persona);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.TiposDocumento = new[] { "CC", "TI", "CE" };
            ViewBag.Roles = new[] { "Administrador", "Empleado", "Optometra", "Cliente" };
            return View(persona);
        }

        // GET: Personas/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null) return NotFound();

            var persona = await _context.Personas.FindAsync(id);
            if (persona == null) return NotFound();

            ViewBag.TiposDocumento = new[] { "CC", "TI", "CE" };
            ViewBag.Roles = new[] { "Administrador", "Empleado", "Optometra", "Cliente" };
            return View(persona);
        }

        // POST: Personas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("IdPersona,TipoDocumento,Documento,PrimerNombre,SegundoNombre,PrimerApellido,SegundoApellido,Correo,Clave,Telefono,Direccion,FechaNacimiento,Activo,Rol")] Persona persona)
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
                    if (!_context.Personas.Any(e => e.IdPersona == persona.IdPersona))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.TiposDocumento = new[] { "CC", "TI", "CE" };
            ViewBag.Roles = new[] { "Administrador", "Empleado", "Optometra", "Cliente" };
            return View(persona);
        }

        // GET: Personas/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null) return NotFound();

            var persona = await _context.Personas
                .FirstOrDefaultAsync(m => m.IdPersona == id);
            if (persona == null) return NotFound();

            return View(persona);
        }

        // POST: Personas/Delete/5 → ahora solo inactiva
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var persona = await _context.Personas.FindAsync(id);
            if (persona != null)
            {
                persona.Activo = false;
                _context.Update(persona);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Personas/Activate/5 → activa una persona inactiva
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(long id)
        {
            var persona = await _context.Personas.FindAsync(id);
            if (persona != null)
            {
                persona.Activo = true;
                _context.Update(persona);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index), new { mostrarInactivos = true });
        }
    }
}
