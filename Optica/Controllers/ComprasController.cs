using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Optica.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Optica.Controllers
{
    public class ComprasController : Controller
    {
        private readonly OpticaContext _context;

        public ComprasController(OpticaContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var compras = _context.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.Producto);
            return View(await compras.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var compra = await _context.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.Producto)
                .FirstOrDefaultAsync(m => m.IdCompra == id);

            if (compra == null) return NotFound();

            return View(compra);
        }

        public IActionResult Create()
        {
            ViewBag.Proveedores = new SelectList(_context.Proveedores, "IdProveedorNit", "Nombre");
            ViewBag.Productos = new SelectList(_context.Productos, "IdProducto", "Nombre");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdCompra,FechaCompra,IdProveedor,IdProducto,Cantidad,PrecioUnitario,MetodoPago,Estado,Observaciones")] Compra compra)
        {
            if (ModelState.IsValid)
            {
                compra.Total = compra.Cantidad * compra.PrecioUnitario;
                _context.Add(compra);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Proveedores = new SelectList(_context.Proveedores, "IdProveedorNit", "Nombre", compra.IdProveedor);
            ViewBag.Productos = new SelectList(_context.Productos, "IdProducto", "Nombre", compra.IdProducto);
            return View(compra);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var compra = await _context.Compras.FindAsync(id);
            if (compra == null) return NotFound();

            ViewBag.Proveedores = new SelectList(_context.Proveedores, "IdProveedorNit", "Nombre", compra.IdProveedor);
            ViewBag.Productos = new SelectList(_context.Productos, "IdProducto", "Nombre", compra.IdProducto);
            return View(compra);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdCompra,FechaCompra,IdProveedor,IdProducto,Cantidad,PrecioUnitario,MetodoPago,Estado,Observaciones")] Compra compra)
        {
            if (id != compra.IdCompra) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    compra.Total = compra.Cantidad * compra.PrecioUnitario;
                    _context.Update(compra);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Compras.Any(e => e.IdCompra == compra.IdCompra))
                        return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(compra);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var compra = await _context.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.Producto)
                .FirstOrDefaultAsync(m => m.IdCompra == id);

            if (compra == null) return NotFound();

            return View(compra);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var compra = await _context.Compras.FindAsync(id);
            if (compra != null)
            {
                _context.Compras.Remove(compra);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
