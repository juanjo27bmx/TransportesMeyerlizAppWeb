using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportesMeyerlizAppWeb.Data;
using TransportesMeyerlizAppWeb.Models;

namespace TransportesMeyerlizAppWeb.Controllers
{
    public class TiposDocumentoController : Controller
    {
        private readonly AppDbContext _context;

        public TiposDocumentoController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index() => View(await _context.TiposDocumento.ToListAsync());

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var tipo = await _context.TiposDocumento.FirstOrDefaultAsync(t => t.IdTipoDocumento == id);
            if (tipo == null) return NotFound();
            return View(tipo);
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TipoDocumento tipo)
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
            var tipo = await _context.TiposDocumento.FindAsync(id);
            if (tipo == null) return NotFound();
            return View(tipo);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TipoDocumento tipo)
        {
            if (id != tipo.IdTipoDocumento) return NotFound();
            if (ModelState.IsValid)
            {
                try { _context.Update(tipo); await _context.SaveChangesAsync(); }
                catch (DbUpdateConcurrencyException) { if (!_context.TiposDocumento.Any(e => e.IdTipoDocumento == tipo.IdTipoDocumento)) return NotFound(); else throw; }
                return RedirectToAction(nameof(Index));
            }
            return View(tipo);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var tipo = await _context.TiposDocumento.FirstOrDefaultAsync(t => t.IdTipoDocumento == id);
            if (tipo == null) return NotFound();
            return View(tipo);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tipo = await _context.TiposDocumento.FindAsync(id);
            if (tipo != null) { _context.TiposDocumento.Remove(tipo); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
