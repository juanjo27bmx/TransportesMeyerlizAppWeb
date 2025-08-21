using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TransportesMeyerlizAppWeb.Data;
using TransportesMeyerlizAppWeb.Models;

namespace TransportesMeyerlizAppWeb.Controllers
{
    public class ClientesController : Controller
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Clientes
        public async Task<IActionResult> Index()
        {
            var clientes = await _context.Clientes
                .Include(c => c.TipoDocumento)
                .ToListAsync();
            return View(clientes);
        }

        // GET: Clientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Clientes
                .Include(c => c.TipoDocumento)
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // GET: Clientes/Create
        public IActionResult Create()
        {
            ViewBag.TiposDocumento = _context.TiposDocumento.ToList();
            return View();
        }

        // POST: Clientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cliente cliente)
        {
            // Validación duplicado
            if (await _context.Clientes.AnyAsync(c => c.NumeroDocumento == cliente.NumeroDocumento))
            {
                ModelState.AddModelError("NumeroDocumento", "Ya existe un cliente con este número de documento.");
            }

            // Validación personalizada
            if (!ValidarCliente(cliente))
            {
                ModelState.AddModelError("", "Validación fallida: Verifica los campos según el tipo de documento.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.TiposDocumento = await _context.TiposDocumento.ToListAsync();
                return View(cliente);
            }

            cliente.Estado = true;
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "✅ Cliente agregado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Clientes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            ViewBag.TiposDocumento = await _context.TiposDocumento.ToListAsync();
            return View(cliente);
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Cliente cliente)
        {
            if (id != cliente.IdCliente) return NotFound();

            // Validación personalizada
            if (!ValidarCliente(cliente))
            {
                ModelState.AddModelError("", "Validación fallida: Verifica los campos según el tipo de documento.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.TiposDocumento = await _context.TiposDocumento.ToListAsync();
                return View(cliente);
            }

            try
            {
                _context.Update(cliente);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "✏️ Cliente actualizado correctamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Clientes.Any(e => e.IdCliente == cliente.IdCliente))
                    return NotFound();
                else
                    throw;
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Clientes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Clientes
                .Include(c => c.TipoDocumento)
                .FirstOrDefaultAsync(m => m.IdCliente == id);

            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes
                .Include(c => c.ContratosAlquiler) // incluir contratos para validar
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null)
            {
                TempData["ErrorMessage"] = "❌ El cliente no existe o ya fue eliminado.";
                return RedirectToAction(nameof(Index));
            }

            if (cliente.ContratosAlquiler.Any())
            {
                TempData["ErrorMessage"] = "❌ No se puede eliminar el cliente porque tiene contratos asociados.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "🗑️ Cliente eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"⚠️ Ocurrió un error al eliminar el cliente: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        // VALIDACIÓN PERSONALIZADA
        private bool ValidarCliente(Cliente cliente)
        {
            var tipoDoc = _context.TiposDocumento.Find(cliente.IdTipoDocumento);
            if (tipoDoc == null) return false;

            if (string.IsNullOrWhiteSpace(cliente.NumeroDocumento))
                return false;

            if (tipoDoc.Codigo == "DNI")
            {
                return cliente.NumeroDocumento.Length == 8
                    && !string.IsNullOrWhiteSpace(cliente.Nombre)
                    && !string.IsNullOrWhiteSpace(cliente.Apellido)
                    && string.IsNullOrWhiteSpace(cliente.RazonSocial);
            }
            else if (tipoDoc.Codigo == "RUC")
            {
                return cliente.NumeroDocumento.Length == 11
                    && !string.IsNullOrWhiteSpace(cliente.RazonSocial)
                    && string.IsNullOrWhiteSpace(cliente.Nombre)
                    && string.IsNullOrWhiteSpace(cliente.Apellido);
            }

            return false;
        }
    }

}
