using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportesMeyerlizAppWeb.Data;
using TransportesMeyerlizAppWeb.Models;

namespace TransportesMeyerlizAppWeb.Controllers
{
    public class MarcasController : Controller
    {
        private readonly AppDbContext _context;
        public MarcasController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index() => View(await _context.Marcas.ToListAsync());

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var marca = await _context.Marcas.FirstOrDefaultAsync(m => m.IdMarca == id);
            if (marca == null) return NotFound();
            return View(marca);
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Marca marca)
        {
            if (ModelState.IsValid) { _context.Add(marca); await _context.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
            return View(marca);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var marca = await _context.Marcas.FindAsync(id);
            if (marca == null) return NotFound();
            return View(marca);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Marca marca)
        {
            if (id != marca.IdMarca) return NotFound();
            if (ModelState.IsValid)
            {
                try { _context.Update(marca); await _context.SaveChangesAsync(); }
                catch (DbUpdateConcurrencyException) { if (!_context.Marcas.Any(e => e.IdMarca == marca.IdMarca)) return NotFound(); else throw; }
                return RedirectToAction(nameof(Index));
            }
            return View(marca);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var marca = await _context.Marcas.FirstOrDefaultAsync(m => m.IdMarca == id);
            if (marca == null) return NotFound();
            return View(marca);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var marca = await _context.Marcas.FindAsync(id);
            if (marca != null) { _context.Marcas.Remove(marca); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
