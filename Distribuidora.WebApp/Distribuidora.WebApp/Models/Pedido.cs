namespace Distribuidora.WebApp.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public string TelefonoCliente { get; set; } = string.Empty;
        public DateTime FechaEntrega { get; set; }
        public string DireccionEntrega { get; set; } = string.Empty;
        public string? Observaciones { get; set; } // Propiedad opcional (nulable)
        public string Estado { get; set; } = string.Empty; // "Pendiente", "En proceso", "Entregado"
        public int VendedorId { get; set; }
        public virtual Usuario Vendedor { get; set; } = null!;
        public virtual ICollection<PedidoProducto> PedidoProductos { get; set; } = new List<PedidoProducto>();
    }
}
