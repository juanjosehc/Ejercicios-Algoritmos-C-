using Distribuidora.WebApp.Data;
using Distribuidora.WebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Distribuidora.WebApp.ViewModels;
using System.Security.Claims;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Distribuidora.WebApp.Controllers
{
    
    public class VentasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VentasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Ventas
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Ventas
                .Include(v => v.Vendedor)
                .Include(v => v.VentaProductos)
                .ThenInclude(vp => vp.Producto);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Ventas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venta = await _context.Ventas
                .Include(v => v.Vendedor)
                .Include(v => v.VentaProductos)
                .ThenInclude(vp => vp.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (venta == null)
            {
                return NotFound();
            }

            return View(venta);
        }

        // GET: Ventas/Create
        public async Task<IActionResult> Create()
        {
            var viewModel = new CreateVentaViewModel
            {
                ProductosDisponibles = new SelectList(await _context.Productos.Where(p => p.Activo).ToListAsync(), "Id", "Nombre")
            };
            return View(viewModel);
        }

        // POST: Ventas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateVentaViewModel viewModel)
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Name);
            var vendedor = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == userEmail);

            if (vendedor == null)
            {
                ModelState.AddModelError("", "Vendedor no encontrado.");
                viewModel.ProductosDisponibles = new SelectList(await _context.Productos.Where(p => p.Activo).ToListAsync(), "Id", "Nombre");
                return View(viewModel);
            }

            var productosSeleccionados = viewModel.Productos.Where(p => p.Cantidad > 0).ToList();

            if (ModelState.IsValid && productosSeleccionados.Any())
            {
                var venta = new Venta
                {
                    Cliente = viewModel.Cliente,
                    FechaVenta = viewModel.FechaVenta,
                    MetodoPago = viewModel.MetodoPago,
                    Estado = viewModel.Estado,
                    VendedorId = vendedor.Id
                };

                foreach (var productoVm in productosSeleccionados)
                {
                    var productoDb = await _context.Productos.FindAsync(productoVm.ProductoId);
                    if (productoDb != null)
                    {
                        venta.VentaProductos.Add(new VentaProducto
                        {
                            ProductoId = productoVm.ProductoId,
                            Cantidad = productoVm.Cantidad,
                            PrecioUnitario = productoDb.PrecioVenta // Se captura el precio actual
                        });
                    }
                }

                _context.Add(venta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["Error"] = "Debe agregar al menos un producto a la venta.";
            viewModel.ProductosDisponibles = new SelectList(await _context.Productos.Where(p => p.Activo).ToListAsync(), "Id", "Nombre");
            return View(viewModel);
        }


        // GET: Ventas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venta = await _context.Ventas.FindAsync(id);
            if (venta == null)
            {
                return NotFound();
            }
            ViewData["VendedorId"] = new SelectList(_context.Usuarios, "Id", "Id", venta.VendedorId);
            return View(venta);
        }

        // POST: Ventas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Cliente,FechaVenta,MetodoPago,Estado,VendedorId")] Venta venta)
        {
            if (id != venta.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(venta);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VentaExists(venta.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["VendedorId"] = new SelectList(_context.Usuarios, "Id", "Id", venta.VendedorId);
            return View(venta);
        }

        // GET: Ventas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venta = await _context.Ventas
                .Include(v => v.Vendedor)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (venta == null)
            {
                return NotFound();
            }

            return View(venta);
        }

        // POST: Ventas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venta = await _context.Ventas.FindAsync(id);
            if (venta != null)
            {
                _context.Ventas.Remove(venta);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VentaExists(int id)
        {
            return _context.Ventas.Any(e => e.Id == id);
        }
    }
}
