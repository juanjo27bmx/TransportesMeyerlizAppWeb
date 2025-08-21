using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportesMeyerlizAppWeb.Data;
using TransportesMeyerlizAppWeb.Models;

namespace TransportesMeyerlizAppWeb.Controllers
{
    public class ModelosController : Controller
    {
        private readonly AppDbContext _context;

        public ModelosController(AppDbContext context) { _context = context; }

        // GET: Modelos
        public async Task<IActionResult> Index()
        {
            var modelos = await _context.Modelos.Include(m => m.Marca).ToListAsync();
            return View(modelos);
        }

        // GET: Modelos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var modelo = await _context.Modelos.Include(m => m.Marca).FirstOrDefaultAsync(m => m.IdModelo == id);
            if (modelo == null) return NotFound();
            return View(modelo);
        }

        // GET: Modelos/Create
        public IActionResult Create()
        {
            ViewData["Marcas"] = _context.Marcas.ToList();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Modelo modelo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(modelo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Marcas"] = _context.Marcas.ToList();
            return View(modelo);
        }

        // GET: Modelos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var modelo = await _context.Modelos.FindAsync(id);
            if (modelo == null) return NotFound();
            ViewData["Marcas"] = _context.Marcas.ToList();
            return View(modelo);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Modelo modelo)
        {
            if (id != modelo.IdModelo) return NotFound();
            if (ModelState.IsValid)
            {
                try { _context.Update(modelo); await _context.SaveChangesAsync(); }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Modelos.Any(e => e.IdModelo == modelo.IdModelo)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["Marcas"] = _context.Marcas.ToList();
            return View(modelo);
        }

        // GET: Modelos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var modelo = await _context.Modelos.Include(m => m.Marca).FirstOrDefaultAsync(m => m.IdModelo == id);
            if (modelo == null) return NotFound();
            return View(modelo);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var modelo = await _context.Modelos.FindAsync(id);
            if (modelo != null) { _context.Modelos.Remove(modelo); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
