namespace Distribuidora.WebApp.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal PrecioVenta { get; set; }
        public string UnidadMedida { get; set; } = string.Empty; // "Kilogramo", "Unidad", etc.
        public bool Activo { get; set; }
    }
}
