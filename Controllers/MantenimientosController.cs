using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportesMeyerlizAppWeb.Data;
using TransportesMeyerlizAppWeb.Models;

namespace TransportesMeyerlizAppWeb.Controllers
{
    public class MantenimientosController : Controller
    {
        private readonly AppDbContext _context;

        public MantenimientosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Mantenimientos
        public async Task<IActionResult> Index()
        {
            var mantenimientos = await _context.Mantenimientos
                .Include(m => m.Vehiculo)
                .Include(m => m.TipoMantenimiento)
                .ToListAsync();

            return View(mantenimientos);
        }

        // GET: Mantenimientos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var mantenimiento = await _context.Mantenimientos
                .Include(m => m.Vehiculo)
                .Include(m => m.TipoMantenimiento)
                .FirstOrDefaultAsync(m => m.IdMantenimiento == id);

            if (mantenimiento == null) return NotFound();

            return View(mantenimiento);
        }

        // GET: Mantenimientos/Create
        public IActionResult Create()
        {
            ViewData["Vehiculos"] = _context.Vehiculos.ToList();
            ViewData["TiposMantenimiento"] = _context.TiposMantenimiento.ToList();
            return View();
        }

        // POST: Mantenimientos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Mantenimiento mantenimiento)
        {
            if (ModelState.IsValid)
            {
                _context.Add(mantenimiento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["Vehiculos"] = _context.Vehiculos.ToList();
            ViewData["TiposMantenimiento"] = _context.TiposMantenimiento.ToList();
            return View(mantenimiento);
        }

        // GET: Mantenimientos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var mantenimiento = await _context.Mantenimientos.FindAsync(id);
            if (mantenimiento == null) return NotFound();

            ViewData["Vehiculos"] = _context.Vehiculos.ToList();
            ViewData["TiposMantenimiento"] = _context.TiposMantenimiento.ToList();
            return View(mantenimiento);
        }

        // POST: Mantenimientos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Mantenimiento mantenimiento)
        {
            if (id != mantenimiento.IdMantenimiento) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mantenimiento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Mantenimientos.Any(m => m.IdMantenimiento == mantenimiento.IdMantenimiento))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["Vehiculos"] = _context.Vehiculos.ToList();
            ViewData["TiposMantenimiento"] = _context.TiposMantenimiento.ToList();
            return View(mantenimiento);
        }

        // GET: Mantenimientos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var mantenimiento = await _context.Mantenimientos
                .Include(m => m.Vehiculo)
                .Include(m => m.TipoMantenimiento)
                .FirstOrDefaultAsync(m => m.IdMantenimiento == id);

            if (mantenimiento == null) return NotFound();

            return View(mantenimiento);
        }

        // POST: Mantenimientos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mantenimiento = await _context.Mantenimientos.FindAsync(id);
            if (mantenimiento != null)
            {
                _context.Mantenimientos.Remove(mantenimiento);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
