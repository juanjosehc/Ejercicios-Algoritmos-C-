using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Distribuidora.WebApp.Data;
using System.Globalization;

[Authorize] // Protege todo el controlador para que solo usuarios autenticados puedan acceder.
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Este método devuelve la vista HTML principal del Dashboard.
    public IActionResult Index()
    {
        return View();
    }

    // --- MÉTODOS QUE DEVUELVEN DATOS (JSON) PARA LOS GRÁFICOS ---

    [HttpGet]
    public async Task<JsonResult> ResumenVentasMes()
    {
        var ventasQuery = _context.Ventas.Where(v => v.FechaVenta.Month == DateTime.Now.Month && v.FechaVenta.Year == DateTime.Now.Year);

        var totalVentas = await ventasQuery.SumAsync(v => v.VentaProductos.Sum(vp => vp.Cantidad * vp.PrecioUnitario));
        var totalPedidos = await _context.Pedidos.CountAsync(p => p.FechaEntrega.Month == DateTime.Now.Month);

        return Json(new { totalVentas = totalVentas.ToString("C"), totalPedidos });
    }

    [HttpGet]
    public async Task<JsonResult> VentasPorDiaSemana()
    {
        var ventas = await _context.Ventas
            .Where(v => v.FechaVenta >= DateTime.Now.AddDays(-7)) // Ventas de los últimos 7 días
            .ToListAsync();

        var data = ventas
            .GroupBy(v => v.FechaVenta.DayOfWeek)
            .Select(g => new {
                Dia = g.Key.ToString(),
                Total = g.Sum(v => v.VentaProductos.Sum(vp => vp.Cantidad * vp.PrecioUnitario))
            })
            .ToList();

        // Ordenar los días de la semana correctamente
        string[] diasOrdenados = { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
        var resultadoOrdenado = diasOrdenados.Select(dia => new {
            Dia = new CultureInfo("es-CO").DateTimeFormat.GetDayName((DayOfWeek)Enum.Parse(typeof(DayOfWeek), dia)), // Traducir a español
            Total = data.FirstOrDefault(d => d.Dia == dia)?.Total ?? 0
        }).ToList();

        return Json(resultadoOrdenado);
    }

    [HttpGet]
    public async Task<JsonResult> ProductosMasVendidos()
    {
        var data = await _context.VentaProductos
            .Include(vp => vp.Producto)
            .GroupBy(vp => vp.Producto.Nombre)
            .Select(g => new {
                Producto = g.Key,
                Cantidad = g.Sum(vp => vp.Cantidad)
            })
            .OrderByDescending(item => item.Cantidad)
            .Take(5) // Tomamos el Top 5
            .ToListAsync();

        return Json(data);
    }

    [HttpGet]
    public async Task<JsonResult> TopClientes()
    {
        var clientes = await _context.Ventas
            .GroupBy(v => v.Cliente)
            .Select(g => new {
                Cliente = g.Key,
                TotalComprado = g.Sum(v => v.VentaProductos.Sum(vp => vp.Cantidad * vp.PrecioUnitario))
            })
            .OrderByDescending(c => c.TotalComprado)
            .ToListAsync();

        var topClientes = clientes.Take(5);
        var bottomClientes = clientes.TakeLast(5);

        return Json(new { top = topClientes, bottom = bottomClientes });
    }
}
