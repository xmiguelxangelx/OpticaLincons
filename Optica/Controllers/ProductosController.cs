using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using optica.Models;
using System.Linq;
using System.Threading.Tasks;

namespace optica.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ProductosController : Controller
    {
        private readonly OpticaContext _context;

        public ProductosController(OpticaContext context)
        {
            _context = context;
        }

        // Listar productos activos
        public async Task<IActionResult> Index()
        {
            var productos = await _context.Producto
                .Where(p => p.Activo)
                .AsNoTracking()
                .ToListAsync();
            return View(productos);
        }

        // Listar productos inactivos
        public async Task<IActionResult> Inactivos()
        {
            var productos = await _context.Producto
                .Where(p => !p.Activo)
                .AsNoTracking()
                .ToListAsync();
            return View(productos);
        }

        // Ver detalles
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var producto = await _context.Producto
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdProducto == id);

            if (producto == null) return NotFound();

            return View(producto);
        }

        // Crear (GET)
        public IActionResult Create()
        {
            return View();
        }

        // Crear (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Producto producto)
        {
            if (!ModelState.IsValid)
                return View(producto);

            _context.Producto.Add(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Editar (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var producto = await _context.Producto.FindAsync(id);
            if (producto == null) return NotFound();

            return View(producto);
        }

        // Editar (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Producto producto)
        {
            if (id != producto.IdProducto) return NotFound();

            if (!ModelState.IsValid)
                return View(producto);

            try
            {
                _context.Update(producto);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _context.Producto.AnyAsync(p => p.IdProducto == producto.IdProducto);
                if (!exists) return NotFound();
                else throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // Inactivar (GET)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var producto = await _context.Producto
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdProducto == id);

            if (producto == null) return NotFound();

            return View(producto);
        }

        // Inactivar (POST)
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var producto = await _context.Producto.FindAsync(id);
            if (producto != null)
            {
                producto.Activo = false;
                _context.Producto.Update(producto);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // Reactivar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivar(int id)
        {
            var producto = await _context.Producto.FindAsync(id);
            if (producto != null)
            {
                producto.Activo = true;
                _context.Producto.Update(producto);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Inactivos));
        }
    }
}
