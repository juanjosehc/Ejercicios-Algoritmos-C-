namespace Distribuidora.WebApp.ViewModels
{
    // Este ViewModel contendrá toda la información para la página de edición de un rol.
    public class EditRolViewModel
    {
        public int RolId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;

        // Una lista de todos los permisos disponibles, para poder mostrarlos como checkboxes.
        public List<PermisoAsignadoViewModel> Permisos { get; set; } = new List<PermisoAsignadoViewModel>();
    }

    // Este pequeño ViewModel representa un único permiso con su estado (marcado o no).
    public class PermisoAsignadoViewModel
    {
        public int PermisoId { get; set; }
        public string NombreModulo { get; set; } = string.Empty;
        public bool Asignado { get; set; } // true si el checkbox debe estar marcado
    }
}