using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Distribuidora.WebApp.Data;
using Distribuidora.WebApp.Models;
using Distribuidora.WebApp.ViewModels;
using System.Security.Claims;

namespace Distribuidora.WebApp.Controllers
{
    public class PedidosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PedidosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Pedidos
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Pedidos
                .Include(p => p.Vendedor)
                .Include(p => p.PedidoProductos)
                .ThenInclude(pp => pp.Producto);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Pedidos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedidos
                .Include(p => p.Vendedor)
                .Include(p => p.PedidoProductos)
                .ThenInclude(pp => pp.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pedido == null)
            {
                return NotFound();
            }

            return View(pedido);
        }

        // GET: Pedidos/Create
        public async Task<IActionResult> Create()
        {
            var viewModel = new CreatePedidoViewModel
            {
                ProductosDisponibles = new SelectList(await _context.Productos.Where(p => p.Activo).ToListAsync(), "Id", "Nombre"),
                // Cargamos solo los usuarios con el rol de "Vendedor"
                VendedoresDisponibles = new SelectList(await _context.Usuarios.Include(u => u.Rol).Where(u => u.Rol.Nombre == "Vendedor").ToListAsync(), "Id", "Nombre")
            };
            return View(viewModel);
        }

        // POST: Pedidos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePedidoViewModel viewModel)
        {
            var productosSeleccionados = viewModel.Productos.Where(p => p.Cantidad > 0).ToList();

            if (ModelState.IsValid && productosSeleccionados.Any())
            {
                var pedido = new Pedido
                {
                    NombreCliente = viewModel.NombreCliente,
                    TelefonoCliente = viewModel.TelefonoCliente,
                    FechaEntrega = viewModel.FechaEntrega,
                    DireccionEntrega = viewModel.DireccionEntrega,
                    Observaciones = viewModel.Observaciones,
                    Estado = "Pendiente",
                    VendedorId = viewModel.VendedorId // Asignamos el vendedor seleccionado
                };

                foreach (var productoVm in productosSeleccionados)
                {
                    var productoDb = await _context.Productos.FindAsync(productoVm.ProductoId);
                    if (productoDb != null)
                    {
                        pedido.PedidoProductos.Add(new PedidoProducto
                        {
                            ProductoId = productoVm.ProductoId,
                            Cantidad = productoVm.Cantidad,
                            PrecioUnitario = productoDb.PrecioVenta
                        });
                    }
                }

                _context.Add(pedido);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["Error"] = "Debe agregar al menos un producto al pedido.";
            viewModel.ProductosDisponibles = new SelectList(await _context.Productos.Where(p => p.Activo).ToListAsync(), "Id", "Nombre");
            viewModel.VendedoresDisponibles = new SelectList(await _context.Usuarios.Include(u => u.Rol).Where(u => u.Rol.Nombre == "Vendedor").ToListAsync(), "Id", "Nombre", viewModel.VendedorId);
            return View(viewModel);
        }

        // GET: Pedidos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedidos
                .Include(p => p.PedidoProductos)
                .ThenInclude(pp => pp.Producto)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null)
            {
                return NotFound();
            }

            var viewModel = new EditPedidoViewModel
            {
                Id = pedido.Id,
                NombreCliente = pedido.NombreCliente,
                TelefonoCliente = pedido.TelefonoCliente,
                FechaEntrega = pedido.FechaEntrega,
                DireccionEntrega = pedido.DireccionEntrega,
                Observaciones = pedido.Observaciones,
                Estado = pedido.Estado,
                VendedorId = pedido.VendedorId, // Pasamos el VendedorId actual
                Productos = pedido.PedidoProductos.Select(pp => new PedidoProductoViewModel
                {
                    ProductoId = pp.ProductoId,
                    Cantidad = pp.Cantidad
                }).ToList(),
                ProductosDisponibles = new SelectList(await _context.Productos.Where(p => p.Activo).ToListAsync(), "Id", "Nombre"),
                VendedoresDisponibles = new SelectList(await _context.Usuarios.Include(u => u.Rol).Where(u => u.Rol.Nombre == "Vendedor").ToListAsync(), "Id", "Nombre", pedido.VendedorId)
            };

            return View(viewModel);
        }

        // POST: Pedidos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditPedidoViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            var productosSeleccionados = viewModel.Productos.Where(p => p.Cantidad > 0).ToList();

            if (ModelState.IsValid && productosSeleccionados.Any())
            {
                try
                {
                    var pedidoAActualizar = await _context.Pedidos
                        .Include(p => p.PedidoProductos)
                        .FirstOrDefaultAsync(p => p.Id == id);

                    if (pedidoAActualizar == null)
                    {
                        return NotFound();
                    }

                    pedidoAActualizar.NombreCliente = viewModel.NombreCliente;
                    pedidoAActualizar.TelefonoCliente = viewModel.TelefonoCliente;
                    pedidoAActualizar.FechaEntrega = viewModel.FechaEntrega;
                    pedidoAActualizar.DireccionEntrega = viewModel.DireccionEntrega;
                    pedidoAActualizar.Observaciones = viewModel.Observaciones;
                    pedidoAActualizar.Estado = viewModel.Estado;
                    pedidoAActualizar.VendedorId = viewModel.VendedorId; // Actualizamos el vendedor

                    _context.PedidoProductos.RemoveRange(pedidoAActualizar.PedidoProductos);

                    foreach (var productoVm in productosSeleccionados)
                    {
                        var productoDb = await _context.Productos.FindAsync(productoVm.ProductoId);
                        if (productoDb != null)
                        {
                            pedidoAActualizar.PedidoProductos.Add(new PedidoProducto
                            {
                                ProductoId = productoVm.ProductoId,
                                Cantidad = productoVm.Cantidad,
                                PrecioUnitario = productoDb.PrecioVenta
                            });
                        }
                    }

                    _context.Update(pedidoAActualizar);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PedidoExists(viewModel.Id))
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

            viewModel.ProductosDisponibles = new SelectList(await _context.Productos.Where(p => p.Activo).ToListAsync(), "Id", "Nombre");
            viewModel.VendedoresDisponibles = new SelectList(await _context.Usuarios.Include(u => u.Rol).Where(u => u.Rol.Nombre == "Vendedor").ToListAsync(), "Id", "Nombre", viewModel.VendedorId);
            return View(viewModel);
        }

        // GET: Pedidos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedidos
                .Include(p => p.Vendedor)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pedido == null)
            {
                return NotFound();
            }

            return View(pedido);
        }

        // POST: Pedidos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido != null)
            {
                _context.Pedidos.Remove(pedido);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PedidoExists(int id)
        {
            return _context.Pedidos.Any(e => e.Id == id);
        }
    }
}
