namespace Distribuidora.WebApp.Models
{
    public class Permiso
    {
        public int Id { get; set; }
        public string NombreModulo { get; set; } = string.Empty; // "Pedidos", "Ventas", etc.
    }
}
