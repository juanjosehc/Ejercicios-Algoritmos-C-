using Distribuidora.WebApp.Data;
using Distribuidora.WebApp.Models;
using Distribuidora.WebApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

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
                .Include(p => p.PedidoProductos) // Incluye la tabla intermedia
                .ThenInclude(pp => pp.Producto); // Incluye el producto desde la tabla intermedia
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
            // Preparamos el ViewModel con la lista de productos disponibles
            var viewModel = new CreatePedidoViewModel
            {
                ProductosDisponibles = new SelectList(await _context.Productos.Where(p => p.Activo).ToListAsync(), "Id", "Nombre")
            };
            return View(viewModel);
        }

        // POST: Pedidos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePedidoViewModel viewModel)
        {
            // Obtener el ID del usuario que ha iniciado sesión
            var userEmail = User.FindFirstValue(ClaimTypes.Name);
            var vendedor = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == userEmail);

            if (vendedor == null)
            {
                // Si no se encuentra al vendedor, es un error.
                ModelState.AddModelError(string.Empty, "No se pudo identificar al vendedor. Por favor, inicie sesión de nuevo.");
                // Volvemos a poblar la lista de productos antes de retornar la vista
                viewModel.ProductosDisponibles = new SelectList(await _context.Productos.Where(p => p.Activo).ToListAsync(), "Id", "Nombre");
                return View(viewModel);
            }

            // Filtramos los productos que realmente tienen una cantidad mayor a 0
            var productosSeleccionados = viewModel.Productos.Where(p => p.Cantidad > 0).ToList();

            if (ModelState.IsValid && productosSeleccionados.Any())
            {
                // 1. Crear el objeto Pedido principal
                var pedido = new Pedido
                {
                    NombreCliente = viewModel.NombreCliente,
                    TelefonoCliente = viewModel.TelefonoCliente,
                    FechaEntrega = viewModel.FechaEntrega,
                    DireccionEntrega = viewModel.DireccionEntrega,
                    Observaciones = viewModel.Observaciones,
                    Estado = "Pendiente", // Estado inicial
                    VendedorId = vendedor.Id
                };

                // 2. Crear la lista de PedidoProducto
                foreach (var productoVm in productosSeleccionados)
                {
                    pedido.PedidoProductos.Add(new PedidoProducto
                    {
                        ProductoId = productoVm.ProductoId,
                        Cantidad = productoVm.Cantidad
                    });
                }

                // 3. Guardar todo en la base de datos
                _context.Add(pedido);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Si el modelo no es válido o no se seleccionaron productos, regresamos a la vista
            ViewData["Error"] = "Debe agregar al menos un producto al pedido.";
            viewModel.ProductosDisponibles = new SelectList(await _context.Productos.Where(p => p.Activo).ToListAsync(), "Id", "Nombre");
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
                Productos = pedido.PedidoProductos.Select(pp => new PedidoProductoViewModel
                {
                    ProductoId = pp.ProductoId,
                    Cantidad = pp.Cantidad
                }).ToList(),
                ProductosDisponibles = new SelectList(await _context.Productos.Where(p => p.Activo).ToListAsync(), "Id", "Nombre")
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

                    // 1. Actualizar datos principales del pedido
                    pedidoAActualizar.NombreCliente = viewModel.NombreCliente;
                    pedidoAActualizar.TelefonoCliente = viewModel.TelefonoCliente;
                    pedidoAActualizar.FechaEntrega = viewModel.FechaEntrega;
                    pedidoAActualizar.DireccionEntrega = viewModel.DireccionEntrega;
                    pedidoAActualizar.Observaciones = viewModel.Observaciones;
                    pedidoAActualizar.Estado = viewModel.Estado;

                    // 2. Borrar productos antiguos y agregar los nuevos
                    _context.PedidoProductos.RemoveRange(pedidoAActualizar.PedidoProductos);

                    foreach (var productoVm in productosSeleccionados)
                    {
                        pedidoAActualizar.PedidoProductos.Add(new PedidoProducto
                        {
                            ProductoId = productoVm.ProductoId,
                            Cantidad = productoVm.Cantidad
                        });
                    }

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

            // Si hay un error, volver a cargar la lista de productos
            viewModel.ProductosDisponibles = new SelectList(await _context.Productos.Where(p => p.Activo).ToListAsync(), "Id", "Nombre");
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
