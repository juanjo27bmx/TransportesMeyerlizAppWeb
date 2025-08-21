using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportesMeyerlizAppWeb.Data;
using TransportesMeyerlizAppWeb.Models;

namespace TransportesMeyerlizAppWeb.Controllers
{
    public class PagosController : Controller
    {
        private readonly AppDbContext _context;

        public PagosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Pagos
        public async Task<IActionResult> Index()
        {
            var pagos = await _context.Pagos
                .Include(p => p.ContratoAlquiler).ThenInclude(c => c.Cliente)
                .Include(p => p.MetodoPago)
                .ToListAsync();

            return View(pagos);
        }

        // GET: Pagos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var pago = await _context.Pagos
                .Include(p => p.ContratoAlquiler).ThenInclude(c => c.Cliente)
                .Include(p => p.MetodoPago)
                .FirstOrDefaultAsync(p => p.IdPago == id);

            if (pago == null) return NotFound();

            return View(pago);
        }

        // GET: Pagos/Create
        public IActionResult Create()
        {
            ViewData["Contratos"] = _context.Contratos
                .Include(c => c.Cliente)
                .ToList();
            ViewData["MetodosPago"] = _context.MetodosPago.ToList();
            return View();
        }

        // POST: Pagos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pago pago)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pago);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["Contratos"] = _context.Contratos.Include(c => c.Cliente).ToList();
            ViewData["MetodosPago"] = _context.MetodosPago.ToList();
            return View(pago);
        }

        // GET: Pagos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var pago = await _context.Pagos.FindAsync(id);
            if (pago == null) return NotFound();

            ViewData["Contratos"] = _context.Contratos
                .Include(c => c.Cliente)
                .ToList();
            ViewData["MetodosPago"] = _context.MetodosPago.ToList();

            return View(pago);
        }

        // POST: Pagos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdPago,IdContrato,IdMetodoPago,Monto,FechaPago")] Pago pago)
        {
            if (id != pago.IdPago) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pago);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Pagos.Any(e => e.IdPago == pago.IdPago))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["Contratos"] = _context.Contratos.Include(c => c.Cliente).ToList();
            ViewData["MetodosPago"] = _context.MetodosPago.ToList();
            return View(pago);
        }

        // GET: Pagos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var pago = await _context.Pagos
                .Include(p => p.ContratoAlquiler).ThenInclude(c => c.Cliente)
                .Include(p => p.MetodoPago)
                .FirstOrDefaultAsync(m => m.IdPago == id);

            if (pago == null) return NotFound();

            return View(pago);
        }

        // POST: Pagos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pago = await _context.Pagos.FindAsync(id);
            if (pago != null)
            {
                _context.Pagos.Remove(pago);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
