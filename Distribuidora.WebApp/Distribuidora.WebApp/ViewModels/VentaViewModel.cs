using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Distribuidora.WebApp.ViewModels
{
    public class CreateVentaViewModel
    {
        public string Cliente { get; set; } = string.Empty;
        public DateTime FechaVenta { get; set; } = DateTime.Now;
        public string MetodoPago { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;

        public List<VentaProductoViewModel> Productos { get; set; } = new List<VentaProductoViewModel>();

        public SelectList? ProductosDisponibles { get; set; }
        public int VendedorId { get; set; }
        public SelectList? VendedoresDisponibles { get; set; }
    }

    public class EditVentaViewModel
    {
        public int Id { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public DateTime FechaVenta { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public int VendedorId { get; set; }

        public List<VentaProductoViewModel> Productos { get; set; } = new List<VentaProductoViewModel>();
        public SelectList? ProductosDisponibles { get; set; }
        public SelectList? VendedoresDisponibles { get; set; }
    }

    public class VentaProductoViewModel
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        // El PrecioUnitario se tomará del producto en el momento de guardar.
    }
}
