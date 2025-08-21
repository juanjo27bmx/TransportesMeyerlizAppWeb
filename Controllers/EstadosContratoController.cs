using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportesMeyerlizAppWeb.Data;
using TransportesMeyerlizAppWeb.Models;

namespace TransportesMeyerlizAppWeb.Controllers
{
    public class EstadosContratoController : Controller
    {
        private readonly AppDbContext _context;
        public EstadosContratoController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index() => View(await _context.EstadosContrato.ToListAsync());
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var estado = await _context.EstadosContrato.FirstOrDefaultAsync(e => e.IdEstadoContrato == id);
            if (estado == null) return NotFound();
            return View(estado);
        }
        public IActionResult Create() => View();
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EstadoContrato estado)
        {
            if (ModelState.IsValid) { _context.Add(estado); await _context.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
            return View(estado);
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var estado = await _context.EstadosContrato.FindAsync(id);
            if (estado == null) return NotFound();
            return View(estado);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EstadoContrato estado)
        {
            if (id != estado.IdEstadoContrato) return NotFound();
            if (ModelState.IsValid)
            {
                try { _context.Update(estado); await _context.SaveChangesAsync(); }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.EstadosContrato.Any(e => e.IdEstadoContrato == estado.IdEstadoContrato)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(estado);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var estado = await _context.EstadosContrato.FirstOrDefaultAsync(e => e.IdEstadoContrato == id);
            if (estado == null) return NotFound();
            return View(estado);
        }
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var estado = await _context.EstadosContrato.FindAsync(id);
            if (estado != null) { _context.EstadosContrato.Remove(estado); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
