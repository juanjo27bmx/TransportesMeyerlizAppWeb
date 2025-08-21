using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportesMeyerlizAppWeb.Data;
using TransportesMeyerlizAppWeb.Models;

namespace TransportesMeyerlizAppWeb.Controllers
{
    public class ContratosController : Controller
    {
        private readonly AppDbContext _context;

        public ContratosController(AppDbContext context)
        {
            _context = context;
        }

        // =============================
        // LISTAR CONTRATOS
        // =============================
        public async Task<IActionResult> Index()
        {
            var contratos = await _context.Contratos
                .Include(c => c.Cliente).ThenInclude(c => c.TipoDocumento)
                .Include(c => c.Vehiculo).ThenInclude(v => v.Modelo)
                .Include(c => c.EstadoContrato)
                .ToListAsync();

            return View(contratos);
        }

        // =============================
        // DETALLES CONTRATO
        // =============================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var contrato = await _context.Contratos
                .Include(c => c.Cliente).ThenInclude(c => c.TipoDocumento)
                .Include(c => c.Vehiculo).ThenInclude(v => v.Modelo)
                .Include(c => c.EstadoContrato)
                .FirstOrDefaultAsync(c => c.IdContrato == id);

            if (contrato == null) return NotFound();

            return View(contrato);
        }

        // =============================
        // CREAR CONTRATO
        // =============================
        public IActionResult Create()
        {
            ViewData["Clientes"] = _context.Clientes.ToList();
            ViewData["Vehiculos"] = _context.Vehiculos.ToList();
            ViewData["Estados"] = _context.EstadosContrato.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContratoAlquiler contrato)
        {
            if (ModelState.IsValid)
            {
                contrato.KmFinal = 0; // Se define solo al finalizar
                contrato.MontoTotal = 0; // Calculado después en SP
                _context.Add(contrato);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["Clientes"] = _context.Clientes.ToList();
            ViewData["Vehiculos"] = _context.Vehiculos.ToList();
            ViewData["Estados"] = _context.EstadosContrato.ToList();
            return View(contrato);
        }

        // =============================
        // EDITAR CONTRATO
        // =============================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var contrato = await _context.Contratos.FindAsync(id);
            if (contrato == null) return NotFound();

            ViewData["Clientes"] = _context.Clientes.ToList();
            ViewData["Vehiculos"] = _context.Vehiculos.ToList();
            ViewData["Estados"] = _context.EstadosContrato.ToList();
            return View(contrato);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ContratoAlquiler contrato)
        {
            if (id != contrato.IdContrato) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contrato);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Contratos.Any(c => c.IdContrato == contrato.IdContrato))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["Clientes"] = _context.Clientes.ToList();
            ViewData["Vehiculos"] = _context.Vehiculos.ToList();
            ViewData["Estados"] = _context.EstadosContrato.ToList();
            return View(contrato);
        }

        // =============================
        // ELIMINAR CONTRATO
        // =============================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var contrato = await _context.Contratos
                .Include(c => c.Cliente)
                .Include(c => c.Vehiculo)
                .Include(c => c.EstadoContrato)
                .FirstOrDefaultAsync(c => c.IdContrato == id);

            if (contrato == null) return NotFound();

            return View(contrato);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contrato = await _context.Contratos.FindAsync(id);
            if (contrato != null)
            {
                _context.Contratos.Remove(contrato);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // =============================
        // FINALIZAR CONTRATO (SP)
        // =============================
        public async Task<IActionResult> Finalizar(int id)
        {
            ViewData["MetodosPago"] = _context.MetodosPago.ToList();

            var contrato = await _context.Contratos
                .Include(c => c.Cliente)
                .Include(c => c.Vehiculo)
                .FirstOrDefaultAsync(c => c.IdContrato == id);

            if (contrato == null) return NotFound();

            return View(contrato);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Finalizar(int id, int kmFinal, int idMetodoPago)
        {
            var contrato = await _context.Contratos.FindAsync(id);
            if (contrato == null) return NotFound();

            // 1. actualizar KmFinal
            contrato.KmFinal = kmFinal;
            _context.Update(contrato);
            await _context.SaveChangesAsync();

            // 2. ejecutar SP
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"EXEC sp_CalcularMontoContrato @IdContrato={id}, @IDMetodoPago={idMetodoPago}");

            // 3. recargar contrato con monto actualizado
            await _context.Entry(contrato).ReloadAsync();

            TempData["Mensaje"] = $"Contrato finalizado. Monto total: {contrato.MontoTotal:C}";

            return RedirectToAction(nameof(Details), new { id = contrato.IdContrato });
        }

        // =============================
        // RENOVAR CONTRATO (SP)
        // =============================
        public async Task<IActionResult> Renovar(int id)
        {
            var contrato = await _context.Contratos
                .Include(c => c.Cliente)
                .Include(c => c.Vehiculo)
                .FirstOrDefaultAsync(c => c.IdContrato == id);

            if (contrato == null) return NotFound();

            return View(contrato);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Renovar(int id, DateTime fechaInicio, DateTime fechaFin, int kmInicial)
        {
            // 1. ejecutar SP que crea un nuevo contrato
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"EXEC sp_RenovarContrato @IdContratoAnterior={id}, @FechaInicio={fechaInicio}, @FechaFin={fechaFin}, @KmInicial={kmInicial}");

            // 2. obtener el contrato más reciente (nuevo)
            var nuevoContrato = await _context.Contratos
                .OrderByDescending(c => c.IdContrato)
                .FirstOrDefaultAsync();

            TempData["Mensaje"] = "Contrato renovado correctamente";

            return RedirectToAction(nameof(Details), new { id = nuevoContrato?.IdContrato });
        }
    }
}
