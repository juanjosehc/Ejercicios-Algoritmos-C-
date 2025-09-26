using Distribuidora.WebApp.Data;
using Distribuidora.WebApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Distribuidora.WebApp.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- ACCIÓN PRINCIPAL: Devuelve la vista HTML ---
        public async Task<IActionResult> Index()
        {
            var hoy = DateTime.Now;
            var primerDiaDelMes = new DateTime(hoy.Year, hoy.Month, 1);
            var primerDiaMesSiguiente = primerDiaDelMes.AddMonths(1);

            var ventasMes = await _context.Ventas
                .Where(v => v.FechaVenta >= primerDiaDelMes && v.FechaVenta < primerDiaMesSiguiente)
                .SelectMany(v => v.VentaProductos)
                .SumAsync(vp => vp.Cantidad * vp.PrecioUnitario);

            var pedidosMes = await _context.Pedidos
                .Where(p => p.FechaEntrega >= primerDiaDelMes && p.FechaEntrega < primerDiaMesSiguiente)
                .CountAsync();

            var viewModel = new DashboardViewModel
            {
                VentasTotalesMes = ventasMes.ToString("C", new CultureInfo("es-CO")),
                PedidosTotalesMes = pedidosMes
            };

            return View(viewModel);
        }

        // --- ENDPOINT DE API PARA GRÁFICO DE VENTAS POR DÍA ---
        [HttpGet]
        public async Task<JsonResult> VentasPorDiaSemanaData()
        {
            var hoy = DateTime.Now.Date;
            var sieteDiasAtras = hoy.AddDays(-6);

            var ventas = await _context.Ventas
                .Where(v => v.FechaVenta.Date >= sieteDiasAtras && v.FechaVenta.Date <= hoy)
                .Select(v => new {
                    Fecha = v.FechaVenta.Date,
                    Total = v.VentaProductos.Sum(vp => vp.Cantidad * vp.PrecioUnitario)
                })
                .ToListAsync();

            var ventasPorFecha = ventas
                .GroupBy(v => v.Fecha)
                .ToDictionary(g => g.Key, g => g.Sum(v => v.Total));

            var diasSemanaLabels = new List<string>();
            var ventasSemanaData = new List<decimal>();
            var cultura = new CultureInfo("es-CO");

            for (int i = 0; i < 7; i++)
            {
                var fecha = sieteDiasAtras.AddDays(i);
                diasSemanaLabels.Add(cultura.DateTimeFormat.GetDayName(fecha.DayOfWeek));
                ventasSemanaData.Add(ventasPorFecha.ContainsKey(fecha) ? ventasPorFecha[fecha] : 0);
            }

            return Json(new { labels = diasSemanaLabels, data = ventasSemanaData });
        }

        // --- ENDPOINT DE API PARA GRÁFICO DE PRODUCTOS MÁS VENDIDOS ---
        [HttpGet]
        public async Task<JsonResult> ProductosMasVendidosData()
        {
            var data = await _context.VentaProductos
                .GroupBy(vp => vp.Producto.Nombre)
                .Select(g => new
                {
                    Producto = g.Key,
                    Cantidad = g.Sum(vp => vp.Cantidad)
                })
                .OrderByDescending(item => item.Cantidad)
                .Take(5)
                .ToListAsync();

            var labels = data.Select(d => d.Producto).ToList();
            var values = data.Select(d => d.Cantidad).ToList();

            return Json(new { labels = labels, data = values });
        }
    }
}