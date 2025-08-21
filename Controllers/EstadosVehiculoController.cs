using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportesMeyerlizAppWeb.Data;
using TransportesMeyerlizAppWeb.Models;

namespace TransportesMeyerlizAppWeb.Controllers
{
    public class EstadosVehiculoController : Controller
    {
        private readonly AppDbContext _context;
        public EstadosVehiculoController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index() => View(await _context.EstadosVehiculo.ToListAsync());

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var estado = await _context.EstadosVehiculo.FirstOrDefaultAsync(e => e.IdEstadoVehiculo == id);
            if (estado == null) return NotFound();
            return View(estado);
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EstadoVehiculo estado)
        {
            if (ModelState.IsValid) { _context.Add(estado); await _context.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
            return View(estado);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var estado = await _context.EstadosVehiculo.FindAsync(id);
            if (estado == null) return NotFound();
            return View(estado);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EstadoVehiculo estado)
        {
            if (id != estado.IdEstadoVehiculo) return NotFound();
            if (ModelState.IsValid)
            {
                try { _context.Update(estado); await _context.SaveChangesAsync(); }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.EstadosVehiculo.Any(e => e.IdEstadoVehiculo == estado.IdEstadoVehiculo)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(estado);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var estado = await _context.EstadosVehiculo.FirstOrDefaultAsync(e => e.IdEstadoVehiculo == id);
            if (estado == null) return NotFound();
            return View(estado);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var estado = await _context.EstadosVehiculo.FindAsync(id);
            if (estado != null) { _context.EstadosVehiculo.Remove(estado); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
