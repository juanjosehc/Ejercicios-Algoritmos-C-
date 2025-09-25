using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Distribuidora.WebApp.Data;
using Distribuidora.WebApp.Models;
using Distribuidora.WebApp.ViewModels; // Importante: Añadir el using para los ViewModels
using System.Security.Claims; // Importante: Para obtener el usuario actual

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
        // Muestra la lista de todas las ventas
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Ventas
                .Include(v => v.Vendedor) // Carga el nombre del Vendedor
                .Include(v => v.VentaProductos) // Carga la tabla intermedia
                .ThenInclude(vp => vp.Producto); // Carga la información del Producto
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Ventas/Details/5
        // Muestra los detalles de una venta específica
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
        // Prepara y muestra el formulario para crear una nueva venta
        public async Task<IActionResult> Create()
        {
            var viewModel = new CreateVentaViewModel
            {
                ProductosDisponibles = new SelectList(await _context.Productos.Where(p => p.Activo).ToListAsync(), "Id", "Nombre"),
                VendedoresDisponibles = new SelectList(await _context.Usuarios.Include(u => u.Rol).Where(u => u.Rol.Nombre == "Vendedor").ToListAsync(), "Id", "Nombre")
            };
            return View(viewModel);
        }

        // POST: Ventas/Create
        // Procesa los datos enviados desde el formulario de creación
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateVentaViewModel viewModel)
        {
            var productosSeleccionados = viewModel.Productos.Where(p => p.Cantidad > 0).ToList();

            if (ModelState.IsValid && productosSeleccionados.Any())
            {
                var venta = new Venta
                {
                    Cliente = viewModel.Cliente,
                    FechaVenta = viewModel.FechaVenta,
                    MetodoPago = viewModel.MetodoPago,
                    Estado = viewModel.Estado,
                    VendedorId = viewModel.VendedorId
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
                            PrecioUnitario = productoDb.PrecioVenta
                        });
                    }
                }

                _context.Add(venta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["Error"] = "Debe agregar al menos un producto a la venta.";
            viewModel.ProductosDisponibles = new SelectList(await _context.Productos.Where(p => p.Activo).ToListAsync(), "Id", "Nombre");
            viewModel.VendedoresDisponibles = new SelectList(await _context.Usuarios.Include(u => u.Rol).Where(u => u.Rol.Nombre == "Vendedor").ToListAsync(), "Id", "Nombre", viewModel.VendedorId);
            return View(viewModel);
        }

        // GET: Ventas/Edit/5
        // Prepara y muestra el formulario para editar una venta existente
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var venta = await _context.Ventas
                .Include(v => v.VentaProductos)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null) return NotFound();

            var viewModel = new EditVentaViewModel
            {
                Id = venta.Id,
                Cliente = venta.Cliente,
                FechaVenta = venta.FechaVenta,
                MetodoPago = venta.MetodoPago,
                Estado = venta.Estado,
                VendedorId = venta.VendedorId,
                Productos = venta.VentaProductos.Select(vp => new VentaProductoViewModel
                {
                    ProductoId = vp.ProductoId,
                    Cantidad = vp.Cantidad
                }).ToList(),
                ProductosDisponibles = new SelectList(await _context.Productos.ToListAsync(), "Id", "Nombre"),
                VendedoresDisponibles = new SelectList(await _context.Usuarios.Include(u => u.Rol).Where(u => u.Rol.Nombre == "Vendedor").ToListAsync(), "Id", "Nombre", venta.VendedorId)
            };

            return View(viewModel);
        }

        // POST: Ventas/Edit/5
        // Procesa los datos enviados desde el formulario de edición
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditVentaViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            var productosSeleccionados = viewModel.Productos.Where(p => p.Cantidad > 0).ToList();

            if (ModelState.IsValid && productosSeleccionados.Any())
            {
                try
                {
                    var ventaAActualizar = await _context.Ventas.Include(v => v.VentaProductos).FirstOrDefaultAsync(v => v.Id == id);
                    if (ventaAActualizar == null) return NotFound();

                    ventaAActualizar.Cliente = viewModel.Cliente;
                    ventaAActualizar.FechaVenta = viewModel.FechaVenta;
                    ventaAActualizar.MetodoPago = viewModel.MetodoPago;
                    ventaAActualizar.Estado = viewModel.Estado;
                    ventaAActualizar.VendedorId = viewModel.VendedorId;

                    _context.VentaProductos.RemoveRange(ventaAActualizar.VentaProductos);

                    foreach (var productoVm in productosSeleccionados)
                    {
                        var productoDb = await _context.Productos.FindAsync(productoVm.ProductoId);
                        if (productoDb != null)
                        {
                            ventaAActualizar.VentaProductos.Add(new VentaProducto
                            {
                                ProductoId = productoVm.ProductoId,
                                Cantidad = productoVm.Cantidad,
                                PrecioUnitario = productoDb.PrecioVenta
                            });
                        }
                    }
                    _context.Update(ventaAActualizar);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VentaExists(viewModel.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            viewModel.ProductosDisponibles = new SelectList(await _context.Productos.ToListAsync(), "Id", "Nombre");
            viewModel.VendedoresDisponibles = new SelectList(await _context.Usuarios.Include(u => u.Rol).Where(u => u.Rol.Nombre == "Vendedor").ToListAsync(), "Id", "Nombre", viewModel.VendedorId);
            return View(viewModel);
        }

        // GET: Ventas/Delete/5
        // Muestra la página de confirmación para eliminar una venta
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
        // Elimina la venta de la base de datos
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

        // Método privado para verificar si una venta existe
        private bool VentaExists(int id)
        {
            return _context.Ventas.Any(e => e.Id == id);
        }
    }
}