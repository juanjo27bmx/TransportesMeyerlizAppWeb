using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TransportesMeyerlizAppWeb.Data;
using TransportesMeyerlizAppWeb.Models;

namespace TransportesMeyerlizAppWeb.Controllers
{
    public class VehiculosController : Controller
    {
        private readonly AppDbContext _context;

        public VehiculosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Vehiculos
        public async Task<IActionResult> Index()
        {
            var vehiculos = await _context.Vehiculos
                .Include(v => v.Modelo)
                    .ThenInclude(m => m.Marca)
                .Include(v => v.EstadoVehiculo)
                .ToListAsync();

            return View(vehiculos);
        }

        // GET: Vehiculos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var vehiculo = await _context.Vehiculos
                .Include(v => v.Modelo)
                    .ThenInclude(m => m.Marca)
                .Include(v => v.EstadoVehiculo)
                .FirstOrDefaultAsync(v => v.IdVehiculo == id);

            if (vehiculo == null) return NotFound();

            return View(vehiculo);
        }

        // GET: Vehiculos/Create
        public IActionResult Create()
        {
            CargarCombos();
            return View();
        }

        // POST: Vehiculos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Vehiculo vehiculo)
        {
            // Validar placa única
            if (await _context.Vehiculos.AnyAsync(v => v.Placa == vehiculo.Placa))
            {
                ModelState.AddModelError("Placa", "La placa ya está registrada.");
            }

            // Validar que el modelo corresponda a la marca
            var modelo = await _context.Modelos
                .Include(m => m.Marca)
                .FirstOrDefaultAsync(m => m.IdModelo == vehiculo.IdModelo);

            if (modelo == null || modelo.Marca.IdMarca != vehiculo.IdMarca)
            {
                ModelState.AddModelError("IdModelo", "El modelo no corresponde a la marca seleccionada.");
            }

            if (ModelState.IsValid)
            {
                vehiculo.FechaRegistro = DateTime.Now;
                _context.Add(vehiculo);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Vehículo creado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            CargarCombos();
            return View(vehiculo);
        }

        // GET: Vehiculos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var vehiculo = await _context.Vehiculos
                .Include(v => v.Modelo)
                    .ThenInclude(m => m.Marca)
                .FirstOrDefaultAsync(v => v.IdVehiculo == id);

            if (vehiculo == null) return NotFound();

            // Asignar IdMarca para el dropdown
            vehiculo.IdMarca = vehiculo.Modelo?.Marca?.IdMarca ?? 0;

            CargarCombos();
            return View(vehiculo);
        }

        // POST: Vehiculos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Vehiculo vehiculo)
        {
            if (id != vehiculo.IdVehiculo) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var vehiculoDb = await _context.Vehiculos.FindAsync(id);
                    if (vehiculoDb == null) return NotFound();

                    // Actualizar solo lo editable
                    vehiculoDb.Anio = vehiculo.Anio;
                    vehiculoDb.Color = vehiculo.Color;
                    vehiculoDb.KmActual = vehiculo.KmActual;
                    vehiculoDb.IdEstadoVehiculo = vehiculo.IdEstadoVehiculo;

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Vehículo actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Vehiculos.AnyAsync(e => e.IdVehiculo == vehiculo.IdVehiculo))
                        return NotFound();
                    else
                        throw;
                }
            }

            // Si falla, recargar combos
            ViewData["EstadosVehiculo"] = new SelectList(_context.EstadosVehiculo, "IdEstadoVehiculo", "Nombre", vehiculo.IdEstadoVehiculo);
            return View(vehiculo);
        }

        // GET: Vehiculos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var vehiculo = await _context.Vehiculos
                .Include(v => v.Modelo)
                    .ThenInclude(m => m.Marca)
                .Include(v => v.EstadoVehiculo)
                .FirstOrDefaultAsync(v => v.IdVehiculo == id);

            if (vehiculo == null) return NotFound();

            return View(vehiculo);
        }

        // POST: Vehiculos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(id);
            if (vehiculo != null)
            {
                _context.Vehiculos.Remove(vehiculo);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Vehículo eliminado correctamente.";
            }
            else
            {
                TempData["ErrorMessage"] = "El vehículo no se encontró o ya fue eliminado.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Vehiculos/GetModelosPorMarca
        public async Task<JsonResult> GetModelosPorMarca(int marcaId)
        {
            var modelos = await _context.Modelos
                .Where(m => m.IdMarca == marcaId)
                .Select(m => new { idModelo = m.IdModelo, nombre = m.Nombre })
                .ToListAsync();
            return Json(modelos);
        }

        // Método privado para cargar combos
        private void CargarCombos()
        {
            ViewData["Marcas"] = new SelectList(_context.Marcas.OrderBy(m => m.Nombre), "IdMarca", "Nombre");
            ViewData["Modelos"] = new SelectList(_context.Modelos.OrderBy(m => m.Nombre), "IdModelo", "Nombre");
            ViewData["EstadosVehiculo"] = new SelectList(_context.EstadosVehiculo.OrderBy(e => e.Nombre), "IdEstadoVehiculo", "Nombre");
        }
    }
}
