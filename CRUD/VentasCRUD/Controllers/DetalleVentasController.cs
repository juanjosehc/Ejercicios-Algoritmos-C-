using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalesManagementApp.Data;
using SalesManagementApp.Models;

namespace SalesManagementApp.Controllers
{
    public class DetalleVentasController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DetalleVentasController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index(int? ventaId)
        {
            var query = _context.DetalleVentas
                .Include(d => d.Venta)
                .Include(d => d.Producto)
                .AsQueryable();
            if (ventaId.HasValue)
                query = query.Where(d => d.VentaId == ventaId.Value);
            return View(await query.AsNoTracking().ToListAsync());
        }

        public IActionResult Create()
        {
            ViewData["VentaId"] = new SelectList(_context.Ventas, "VentaId", "VentaId");
            ViewData["ProductoId"] = new SelectList(_context.Productos, "ProductoId", "Nombre");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DetalleVenta detalle)
        {
            if (!ModelState.IsValid)
            {
                ViewData["VentaId"] = new SelectList(_context.Ventas, "VentaId", "VentaId", detalle.VentaId);
                ViewData["ProductoId"] = new SelectList(_context.Productos, "ProductoId", "Nombre", detalle.ProductoId);
                return View(detalle);
            }

            // Calcular Subtotal: Precio * Cantidad
            var producto = await _context.Productos.FindAsync(detalle.ProductoId);
            detalle.Subtotal = (producto?.Precio ?? 0) * detalle.Cantidad;

            _context.Add(detalle);

            // Actualizar Total de la Venta
            var venta = await _context.Ventas.Include(v => v.DetalleVentas).FirstOrDefaultAsync(v => v.VentaId == detalle.VentaId);
            if (venta != null)
            {
                await _context.SaveChangesAsync();
                venta.Total = await _context.DetalleVentas
                    .Where(d => d.VentaId == venta.VentaId)
                    .SumAsync(d => d.Subtotal);
                _context.Update(venta);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { ventaId = detalle.VentaId });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var detalle = await _context.DetalleVentas.FindAsync(id);
            if (detalle == null) return NotFound();
            ViewData["VentaId"] = new SelectList(_context.Ventas, "VentaId", "VentaId", detalle.VentaId);
            ViewData["ProductoId"] = new SelectList(_context.Productos, "ProductoId", "Nombre", detalle.ProductoId);
            return View(detalle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DetalleVenta detalle)
        {
            if (id != detalle.DetalleVentaId) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewData["VentaId"] = new SelectList(_context.Ventas, "VentaId", "VentaId", detalle.VentaId);
                ViewData["ProductoId"] = new SelectList(_context.Productos, "ProductoId", "Nombre", detalle.ProductoId);
                return View(detalle);
            }

            // Recalcular Subtotal
            var producto = await _context.Productos.FindAsync(detalle.ProductoId);
            detalle.Subtotal = (producto?.Precio ?? 0) * detalle.Cantidad;

            _context.Update(detalle);
            await _context.SaveChangesAsync();

            // Recalcular total de la venta
            var venta = await _context.Ventas.FindAsync(detalle.VentaId);
            if (venta != null)
            {
                venta.Total = await _context.DetalleVentas
                    .Where(d => d.VentaId == venta.VentaId)
                    .SumAsync(d => d.Subtotal);
                _context.Update(venta);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index), new { ventaId = detalle.VentaId });
        }

        public async Task<IActionResult> Delete(int id)
        {
            var detalle = await _context.DetalleVentas
                .Include(d => d.Venta)
                .Include(d => d.Producto)
                .FirstOrDefaultAsync(d => d.DetalleVentaId == id);
            if (detalle == null) return NotFound();
            return View(detalle);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detalle = await _context.DetalleVentas.FindAsync(id);
            if (detalle != null)
            {
                int ventaId = detalle.VentaId;
                _context.DetalleVentas.Remove(detalle);
                await _context.SaveChangesAsync();

                // Recalcular total
                var venta = await _context.Ventas.FindAsync(ventaId);
                if (venta != null)
                {
                    venta.Total = await _context.DetalleVentas
                        .Where(d => d.VentaId == venta.VentaId)
                        .SumAsync(d => d.Subtotal);
                    _context.Update(venta);
                    await _context.SaveChangesAsync();
                }
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var detalle = await _context.DetalleVentas
                .Include(d => d.Venta)
                .Include(d => d.Producto)
                .FirstOrDefaultAsync(d => d.DetalleVentaId == id);
            if (detalle == null) return NotFound();
            return View(detalle);
        }
    }
}