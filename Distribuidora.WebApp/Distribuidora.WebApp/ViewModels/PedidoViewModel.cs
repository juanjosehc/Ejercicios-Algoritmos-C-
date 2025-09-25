using Distribuidora.WebApp.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Distribuidora.WebApp.ViewModels
{
    public class CreatePedidoViewModel
    {
        // Datos del Pedido
        public string NombreCliente { get; set; } = string.Empty;
        public string TelefonoCliente { get; set; } = string.Empty;
        public DateTime FechaEntrega { get; set; } = DateTime.Now;
        public string DireccionEntrega { get; set; } = string.Empty;
        public string? Observaciones { get; set; }

        // Lista de productos seleccionados para el pedido
        public List<PedidoProductoViewModel> Productos { get; set; } = new List<PedidoProductoViewModel>();

        // Para llenar el dropdown de productos en la vista
        public SelectList? ProductosDisponibles { get; set; }
        public int VendedorId { get; set; }
        public SelectList? VendedoresDisponibles { get; set; }
    }

    public class PedidoProductoViewModel
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
    }

    public class EditPedidoViewModel
    {
        public int Id { get; set; } // <-- La diferencia principal
        public string NombreCliente { get; set; } = string.Empty;
        public string TelefonoCliente { get; set; } = string.Empty;
        public DateTime FechaEntrega { get; set; } = DateTime.Now;
        public string DireccionEntrega { get; set; } = string.Empty;
        public string? Observaciones { get; set; }
        public string Estado { get; set; } = string.Empty;

        public List<PedidoProductoViewModel> Productos { get; set; } = new List<PedidoProductoViewModel>();
        public SelectList? ProductosDisponibles { get; set; }
        public int VendedorId { get; set; }
        public SelectList? VendedoresDisponibles { get; set; }
    }
}
