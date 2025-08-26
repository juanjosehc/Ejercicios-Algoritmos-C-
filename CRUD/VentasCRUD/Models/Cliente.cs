using System.ComponentModel.DataAnnotations;

namespace SalesManagementApp.Models
{
    public class Cliente
    {
        public int ClienteId { get; set; }

        [Required, StringLength(200)]
        public string Nombre { get; set; } = string.Empty;

        [Required, StringLength(300)]
        public string Direccion { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Telefono { get; set; } = string.Empty;

        public ICollection<Venta>? Ventas { get; set; }
    }
}