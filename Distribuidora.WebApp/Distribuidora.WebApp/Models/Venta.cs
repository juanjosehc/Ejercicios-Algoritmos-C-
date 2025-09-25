namespace Distribuidora.WebApp.Models
{
    public class Venta
    {
        public int Id { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public DateTime FechaVenta { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty; // "Completada", "Pendiente", "Anulada"
        public int VendedorId { get; set; }
        public virtual Usuario Vendedor { get; set; } = null!;
        public virtual ICollection<VentaProducto> VentaProductos { get; set; } = new List<VentaProducto>();
    }
}
