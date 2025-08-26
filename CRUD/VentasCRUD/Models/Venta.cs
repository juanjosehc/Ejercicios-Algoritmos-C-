using System.ComponentModel.DataAnnotations.Schema;

namespace SalesManagementApp.Models
{
    public class Venta
    {
        public int VentaId { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        public List<DetalleVenta> DetalleVentas { get; set; } = new();
    }
}