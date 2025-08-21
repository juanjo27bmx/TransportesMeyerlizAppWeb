using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportesMeyerlizAppWeb.Data;
using TransportesMeyerlizAppWeb.Models;

namespace TransportesMeyerlizAppWeb.Controllers
{
    public class MetodosPagoController : Controller
    {
        private readonly AppDbContext _context;
        public MetodosPagoController(AppDbContext context) { _context = context; }

        // GET: MetodosPago
        public async Task<IActionResult> Index()
        {
            return View(await _context.MetodosPago.ToListAsync());
        }

        // GET: MetodosPago/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var metodo = await _context.MetodosPago.FirstOrDefaultAsync(m => m.IdMetodoPago == id);
            if (metodo == null) return NotFound();
            return View(metodo);
        }

        // GET: MetodosPago/Create
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MetodoPago metodo)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(metodo);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", "Error al guardar en la base de datos: " + ex.Message);
                }
            }
            return View(metodo);
        }

        // GET: MetodosPago/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var metodo = await _context.MetodosPago.FindAsync(id);
            if (metodo == null) return NotFound();
            return View(metodo);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MetodoPago metodo)
        {
            if (id != metodo.IdMetodoPago) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(metodo);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.MetodosPago.Any(e => e.IdMetodoPago == metodo.IdMetodoPago))
                        return NotFound();
                    else
                        throw;
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", "Error al actualizar en la base de datos: " + ex.Message);
                }
            }
            return View(metodo);
        }

        // GET: MetodosPago/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var metodo = await _context.MetodosPago.FirstOrDefaultAsync(m => m.IdMetodoPago == id);
            if (metodo == null) return NotFound();
            return View(metodo);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var metodo = await _context.MetodosPago.FindAsync(id);
            if (metodo != null)
            {
                _context.MetodosPago.Remove(metodo);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
