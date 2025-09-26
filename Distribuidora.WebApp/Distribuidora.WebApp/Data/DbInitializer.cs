using Distribuidora.WebApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Distribuidora.WebApp.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Roles.Any())
            {
                return; // La base de datos ya ha sido inicializada.
            }

            // 1. Crear Roles, Permisos y Usuarios
            var roles = new Rol[]
            {
                new Rol{Nombre="Administrador", Descripcion="Acceso total al sistema", Activo=true},
                new Rol{Nombre="Vendedor", Descripcion="Registra ventas y pedidos", Activo=true}
            };
            context.Roles.AddRange(roles);
            context.SaveChanges();

            var permisos = new Permiso[]
            {
                new Permiso{NombreModulo="Dashboard"}, new Permiso{NombreModulo="Pedidos"},
                new Permiso{NombreModulo="Ventas"}, new Permiso{NombreModulo="Productos"},
                new Permiso{NombreModulo="Usuarios"}, new Permiso{NombreModulo="Roles"}
            };
            context.Permisos.AddRange(permisos);
            context.SaveChanges();

            var adminRol = roles.First(r => r.Nombre == "Administrador");
            var vendedorRol = roles.First(r => r.Nombre == "Vendedor");

            foreach (var permiso in permisos)
            {
                context.RolPermisos.Add(new RolPermiso { RolId = adminRol.Id, PermisoId = permiso.Id });
            }
            context.SaveChanges();

            var users = new Usuario[]
            {
                new Usuario { Nombre = "Admin Principal", Email = "admin@dominio.com", PasswordHash = "admin123", Activo = true, RolId = adminRol.Id },
                new Usuario { Nombre = "Juan Ventas", Email = "juan@ventas.com", PasswordHash = "vendedor123", Activo = true, RolId = vendedorRol.Id }
            };
            context.Usuarios.AddRange(users);
            context.SaveChanges();

            // 2. Crear Productos de prueba
            var productos = new Producto[]
            {
                new Producto{Nombre="Arroz 1kg", Categoria="Granos", PrecioVenta=4500, UnidadMedida="Unidad", Activo=true},
                new Producto{Nombre="Aceite 1L", Categoria="Aceites", PrecioVenta=9500, UnidadMedida="Litro", Activo=true},
                new Producto{Nombre="Atún en aceite", Categoria="Enlatados", PrecioVenta=5200, UnidadMedida="Unidad", Activo=true},
                new Producto{Nombre="Lentejas 500g", Categoria="Granos", PrecioVenta=2500, UnidadMedida="Unidad", Activo=true},
                new Producto{Nombre="Frijoles 500g", Categoria="Granos", PrecioVenta=3800, UnidadMedida="Unidad", Activo=true},
                new Producto{Nombre="Pasta Doria 250g", Categoria="Pastas", PrecioVenta=1800, UnidadMedida="Paquete", Activo=true},
                new Producto{Nombre="Café Sello Rojo 500g", Categoria="Bebidas", PrecioVenta=12000, UnidadMedida="Paquete", Activo=true},
                new Producto{Nombre="Maíz enlatado", Categoria="Enlatados", PrecioVenta=3500, UnidadMedida="Lata", Activo=true},
                new Producto{Nombre="Azúcar 1kg", Categoria="Endulzantes", PrecioVenta=4800, UnidadMedida="Paquete", Activo=true}
            };
            context.Productos.AddRange(productos);
            context.SaveChanges();

            var vendedor = users.First(u => u.Rol.Nombre == "Vendedor");
            var arroz = productos.First(p => p.Nombre == "Arroz 1kg");
            var aceite = productos.First(p => p.Nombre == "Aceite 1L");
            var atun = productos.First(p => p.Nombre == "Atún en aceite");
            var cafe = productos.First(p => p.Nombre == "Café Sello Rojo 500g");
            var pasta = productos.First(p => p.Nombre == "Pasta Doria 250g");
            var maiz = productos.First(p => p.Nombre == "Maíz enlatado");
            var frijoles = productos.First(p => p.Nombre == "Frijoles 500g");
            var azucar = productos.First(p => p.Nombre == "Azúcar 1kg");

            // 3. Crear Ventas de prueba
            var ventas = new List<Venta>
            {
                new Venta { Cliente = "Tienda La Esquina", FechaVenta = DateTime.Now.AddDays(-5), MetodoPago = "Efectivo", Estado = "Completada", VendedorId = vendedor.Id,
                    VentaProductos = new List<VentaProducto> {
                        new VentaProducto { ProductoId = arroz.Id, Cantidad = 20, PrecioUnitario = arroz.PrecioVenta },
                        new VentaProducto { ProductoId = aceite.Id, Cantidad = 10, PrecioUnitario = aceite.PrecioVenta }
                    }},
                new Venta { Cliente = "Supermercado El Ahorro", FechaVenta = DateTime.Now.AddDays(-2), MetodoPago = "Transferencia", Estado = "Completada", VendedorId = vendedor.Id,
                    VentaProductos = new List<VentaProducto> {
                        new VentaProducto { ProductoId = atun.Id, Cantidad = 50, PrecioUnitario = atun.PrecioVenta },
                        new VentaProducto { ProductoId = cafe.Id, Cantidad = 15, PrecioUnitario = cafe.PrecioVenta }
                    }},
                new Venta { Cliente = "Minimercado La Surtidora", FechaVenta = DateTime.Now, MetodoPago = "Efectivo", Estado = "Completada", VendedorId = vendedor.Id,
                    VentaProductos = new List<VentaProducto> {
                        new VentaProducto { ProductoId = pasta.Id, Cantidad = 30, PrecioUnitario = pasta.PrecioVenta },
                        new VentaProducto { ProductoId = maiz.Id, Cantidad = 24, PrecioUnitario = maiz.PrecioVenta }
                    }},
                new Venta { Cliente = "Supermercado El Ahorro", FechaVenta = DateTime.Now.AddDays(-1), MetodoPago = "Nequi", Estado = "Completada", VendedorId = vendedor.Id,
                    VentaProductos = new List<VentaProducto> {
                        new VentaProducto { ProductoId = frijoles.Id, Cantidad = 40, PrecioUnitario = frijoles.PrecioVenta },
                        new VentaProducto { ProductoId = arroz.Id, Cantidad = 10, PrecioUnitario = arroz.PrecioVenta }
                    }},
                new Venta { Cliente = "Restaurante Sabor Casero", FechaVenta = DateTime.Now.AddDays(-3), MetodoPago = "Efectivo", Estado = "Completada", VendedorId = vendedor.Id,
                    VentaProductos = new List<VentaProducto> {
                        new VentaProducto { ProductoId = aceite.Id, Cantidad = 15, PrecioUnitario = aceite.PrecioVenta }
                    }},
                new Venta { Cliente = "Tienda La Esquina", FechaVenta = DateTime.Now.AddDays(-6), MetodoPago = "Tarjeta", Estado = "Completada", VendedorId = vendedor.Id,
                    VentaProductos = new List<VentaProducto> {
                        new VentaProducto { ProductoId = cafe.Id, Cantidad = 5, PrecioUnitario = cafe.PrecioVenta },
                        new VentaProducto { ProductoId = azucar.Id, Cantidad = 10, PrecioUnitario = azucar.PrecioVenta }
                    }}
            };
            context.Ventas.AddRange(ventas);
            context.SaveChanges();

            // 4. Crear Pedidos de prueba
            var pedidos = new List<Pedido>
            {
                new Pedido { NombreCliente = "Restaurante Sabor Casero", TelefonoCliente = "3101234567", FechaEntrega = DateTime.Now.AddDays(2), DireccionEntrega = "Calle Falsa 123", Observaciones = "Entregar por la tarde", Estado = "Pendiente", VendedorId = vendedor.Id,
                    PedidoProductos = new List<PedidoProducto>{
                        new PedidoProducto { ProductoId = arroz.Id, Cantidad = 30, PrecioUnitario = arroz.PrecioVenta },
                        new PedidoProducto { ProductoId = aceite.Id, Cantidad = 12, PrecioUnitario = aceite.PrecioVenta }
                    }},
                new Pedido { NombreCliente = "Cafetería El Buen Gusto", TelefonoCliente = "3209876543", FechaEntrega = DateTime.Now.AddDays(1), DireccionEntrega = "Avenida Siempre Viva 742", Estado = "En proceso", VendedorId = vendedor.Id,
                    PedidoProductos = new List<PedidoProducto>{
                        new PedidoProducto { ProductoId = cafe.Id, Cantidad = 10, PrecioUnitario = cafe.PrecioVenta }
                    }},
                new Pedido { NombreCliente = "Panadería Delicias", TelefonoCliente = "3005554433", FechaEntrega = DateTime.Now.AddDays(-1), DireccionEntrega = "Carrera 4 5-6", Estado = "Entregado", VendedorId = vendedor.Id,
                    PedidoProductos = new List<PedidoProducto>{
                        new PedidoProducto { ProductoId = azucar.Id, Cantidad = 25, PrecioUnitario = azucar.PrecioVenta }
                    }},
                new Pedido { NombreCliente = "Pizzería Donatello", TelefonoCliente = "3151112233", FechaEntrega = DateTime.Now.AddDays(3), DireccionEntrega = "Circular 2 # 70-30", Estado = "Pendiente", VendedorId = vendedor.Id,
                    PedidoProductos = new List<PedidoProducto>{
                        new PedidoProducto { ProductoId = maiz.Id, Cantidad = 40, PrecioUnitario = maiz.PrecioVenta },
                        new PedidoProducto { ProductoId = aceite.Id, Cantidad = 5, PrecioUnitario = aceite.PrecioVenta }
                    }},
                new Pedido { NombreCliente = "Hotel Colombia Real", TelefonoCliente = "3184445566", FechaEntrega = DateTime.Now.AddDays(-3), DireccionEntrega = "Calle 10 # 43a-10", Estado = "Entregado", VendedorId = vendedor.Id,
                    PedidoProductos = new List<PedidoProducto>{
                        new PedidoProducto { ProductoId = cafe.Id, Cantidad = 50, PrecioUnitario = cafe.PrecioVenta },
                        new PedidoProducto { ProductoId = azucar.Id, Cantidad = 50, PrecioUnitario = azucar.PrecioVenta },
                        new PedidoProducto { ProductoId = arroz.Id, Cantidad = 10, PrecioUnitario = arroz.PrecioVenta }
                    }}
            };
            context.Pedidos.AddRange(pedidos);

            // Guardar todos los cambios finales
            context.SaveChanges();
        }
    }
}