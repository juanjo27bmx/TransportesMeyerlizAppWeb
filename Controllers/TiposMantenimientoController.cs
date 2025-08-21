using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportesMeyerlizAppWeb.Data;
using TransportesMeyerlizAppWeb.Models;

namespace TransportesMeyerlizAppWeb.Controllers
{
    public class TiposMantenimientoController : Controller
    {
        private readonly AppDbContext _context;
        public TiposMantenimientoController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index() => View(await _context.TiposMantenimiento.ToListAsync());

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var tipo = await _context.TiposMantenimiento.FirstOrDefaultAsync(t => t.IdTipoMantenimiento == id);
            if (tipo == null) return NotFound();
            return View(tipo);
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TipoMantenimiento tipo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tipo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tipo);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var tipo = await _context.TiposMantenimiento.FindAsync(id);
            if (tipo == null) return NotFound();
            return View(tipo);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TipoMantenimiento tipo)
        {
            if (id != tipo.IdTipoMantenimiento) return NotFound();
            if (ModelState.IsValid)
            {
                try { _context.Update(tipo); await _context.SaveChangesAsync(); }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TiposMantenimiento.Any(e => e.IdTipoMantenimiento == tipo.IdTipoMantenimiento)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(tipo);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var tipo = await _context.TiposMantenimiento.FirstOrDefaultAsync(t => t.IdTipoMantenimiento == id);
            if (tipo == null) return NotFound();
            return View(tipo);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tipo = await _context.TiposMantenimiento.FindAsync(id);
            if (tipo != null) { _context.TiposMantenimiento.Remove(tipo); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
