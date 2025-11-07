using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Optica.Models;

namespace Optica.Controllers
{
    public class HistoriaClinicaController : Controller
    {
        private readonly OpticaContext _context;

        public HistoriaClinicaController(OpticaContext context)
        {
            _context = context;
        }

        // GET: HistoriaClinica
        public async Task<IActionResult> Index()
        {
            var lista = await _context.HistoriaClinicas
                                      .AsNoTracking()
                                      .OrderByDescending(h => h.IdHistoriaClinica)
                                      .ToListAsync();
            return View(lista);
        }

        // GET: HistoriaClinica/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var hc = await _context.HistoriaClinicas
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(m => m.IdHistoriaClinica == id);
            if (hc == null) return NotFound();

            return View(hc);
        }

        // GET: HistoriaClinica/Create
        public IActionResult Create()
        {
            return View(new HistoriaClinica
            {
                FechaCreacion = DateTime.UtcNow.Date,
                Activo = true
            });
        }

        // POST: HistoriaClinica/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdHistoriaClinica,FechaCreacion,Activo")] HistoriaClinica hc)
        {
            if (!ModelState.IsValid) return View(hc);

            if (hc.FechaCreacion == null || hc.FechaCreacion == default)
                hc.FechaCreacion = DateTime.UtcNow.Date;

            _context.HistoriaClinicas.Add(hc);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: HistoriaClinica/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var hc = await _context.HistoriaClinicas.FindAsync(id);
            if (hc == null) return NotFound();

            return View(hc);
        }

        // POST: HistoriaClinica/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdHistoriaClinica,FechaCreacion,Activo")] HistoriaClinica hc)
        {
            if (id != hc.IdHistoriaClinica) return NotFound();
            if (!ModelState.IsValid) return View(hc);

            try
            {
                _context.Update(hc);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var existe = await _context.HistoriaClinicas.AnyAsync(e => e.IdHistoriaClinica == id);
                if (!existe) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: HistoriaClinica/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var hc = await _context.HistoriaClinicas
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(m => m.IdHistoriaClinica == id);
            if (hc == null) return NotFound();

            return View(hc);
        }

        // POST: HistoriaClinica/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hc = await _context.HistoriaClinicas.FindAsync(id);
            if (hc != null)
            {
                _context.HistoriaClinicas.Remove(hc);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
