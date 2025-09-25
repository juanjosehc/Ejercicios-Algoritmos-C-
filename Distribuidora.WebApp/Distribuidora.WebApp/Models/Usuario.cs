namespace Distribuidora.WebApp.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty; // Guardaremos la contraseña encriptada
        public bool Activo { get; set; }
        public int RolId { get; set; }
        public virtual Rol Rol { get; set; } = null!;
    }

}
