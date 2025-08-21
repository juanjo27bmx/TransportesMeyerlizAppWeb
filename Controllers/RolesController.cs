using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportesMeyerlizAppWeb.Data;
using TransportesMeyerlizAppWeb.Models;

namespace TransportesMeyerlizAppWeb.Controllers
{
    public class RolesController : Controller
    {
        private readonly AppDbContext _context;
        public RolesController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index() => View(await _context.RolesSistema.ToListAsync());

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var rol = await _context.RolesSistema.FirstOrDefaultAsync(r => r.IdRol == id);
            if (rol == null) return NotFound();
            return View(rol);
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RolSistema rol)
        {
            if (ModelState.IsValid)
            {
                _context.Add(rol);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(rol);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var rol = await _context.RolesSistema.FindAsync(id);
            if (rol == null) return NotFound();
            return View(rol);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RolSistema rol)
        {
            if (id != rol.IdRol) return NotFound();
            if (ModelState.IsValid)
            {
                try { _context.Update(rol); await _context.SaveChangesAsync(); }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.RolesSistema.Any(e => e.IdRol == rol.IdRol)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(rol);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var rol = await _context.RolesSistema.FirstOrDefaultAsync(r => r.IdRol == id);
            if (rol == null) return NotFound();
            return View(rol);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rol = await _context.RolesSistema.FindAsync(id);
            if (rol != null) { _context.RolesSistema.Remove(rol); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
