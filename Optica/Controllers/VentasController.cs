using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Optica.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Optica.Controllers
{
    public class VentasController : Controller
    {
        private readonly OpticaContext _context;

        public VentasController(OpticaContext context)
        {
            _context = context;
        }

        // GET: Ventas
        public async Task<IActionResult> Index()
        {
            // Incluye nombres de paciente/empleado si existen en Persona
            var ventas = await _context.Ventas
                .AsNoTracking()
                .ToListAsync();

            return View(ventas);
        }

        // GET: Ventas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var venta = await _context.Ventas
                .FirstOrDefaultAsync(m => m.IdVenta == id);

            if (venta == null) return NotFound();

            return View(venta);
        }

        // GET: Ventas/Create
        public IActionResult Create()
        {
            // Si quieres combos de Personas (opcional)
            ViewBag.Pacientes = _context.Personas
                .Where(p => p.Rol == "Cliente" && p.Activo)
                .Select(p => new { p.IdPersona, Nombre = p.PrimerNombre + " " + p.PrimerApellido })
                .ToList();

            ViewBag.Empleados = _context.Personas
                .Where(p => p.Rol != "Cliente" && p.Activo)
                .Select(p => new { p.IdPersona, Nombre = p.PrimerNombre + " " + p.PrimerApellido })
                .ToList();

            return View();
        }

        // POST: Ventas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Fecha,Total,Abono,FechaEntrega,IdUsuarioPaciente,IdUsuarioEmpleado")] Venta venta)
        {
            if (ModelState.IsValid)
            {
                _context.Add(venta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(venta);
        }

        // GET: Ventas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var venta = await _context.Ventas.FindAsync(id);
            if (venta == null) return NotFound();

            return View(venta);
        }

        // POST: Ventas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdVenta,Fecha,Total,Abono,FechaEntrega,IdUsuarioPaciente,IdUsuarioEmpleado")] Venta venta)
        {
            if (id != venta.IdVenta) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(venta);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Ventas.AnyAsync(e => e.IdVenta == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(venta);
        }

        // GET: Ventas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var venta = await _context.Ventas
                .FirstOrDefaultAsync(m => m.IdVenta == id);
            if (venta == null) return NotFound();

            return View(venta);
        }

        // POST: Ventas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venta = await _context.Ventas.FindAsync(id);
            if (venta != null)
            {
                _context.Ventas.Remove(venta);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
