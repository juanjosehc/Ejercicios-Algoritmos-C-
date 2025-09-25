using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Distribuidora.WebApp.ViewModels
{
    public class CreateUsuarioViewModel
    {
        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool Activo { get; set; }

        [Display(Name = "Rol")]
        public int RolId { get; set; }

        public SelectList? RolesDisponibles { get; set; }
    }
}
