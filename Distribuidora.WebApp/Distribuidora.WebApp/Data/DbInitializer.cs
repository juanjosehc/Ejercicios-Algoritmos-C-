using Distribuidora.WebApp.Models;
using System.Linq;

namespace Distribuidora.WebApp.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // 1. Revisar si ya existen roles. Si es así, no hacer nada.
            if (context.Roles.Any())
            {
                return;   // La BD ya ha sido inicializada.
            }

            // 2. Crear Roles
            var roles = new Rol[]
            {
                new Rol{Nombre="Administrador", Descripcion="Acceso total al sistema", Activo=true},
                new Rol{Nombre="Gerente", Descripcion="Supervisa ventas y pedidos", Activo=true},
                new Rol{Nombre="Vendedor", Descripcion="Registra ventas y pedidos", Activo=true},
                new Rol{Nombre="Domiciliario", Descripcion="Gestiona entrega de pedidos", Activo=true}
            };
            context.Roles.AddRange(roles);
            context.SaveChanges();

            // 3. Crear Permisos
            var permisos = new Permiso[]
            {
                new Permiso{NombreModulo="Dashboard"},
                new Permiso{NombreModulo="Pedidos"},
                new Permiso{NombreModulo="Ventas"},
                new Permiso{NombreModulo="Productos"},
                new Permiso{NombreModulo="Usuarios"},
                new Permiso{NombreModulo="Roles"}
            };
            context.Permisos.AddRange(permisos);
            context.SaveChanges();

            // 4. (Opcional) Asignar todos los permisos al rol de Administrador
            var adminRol = context.Roles.First(r => r.Nombre == "Administrador");
            var todosLosPermisos = context.Permisos.ToList();
            foreach (var permiso in todosLosPermisos)
            {
                context.RolPermisos.Add(new RolPermiso { RolId = adminRol.Id, PermisoId = permiso.Id });
            }
            context.SaveChanges();

            // 5. Crear un usuario Administrador por defecto si no existe ninguno
            if (!context.Usuarios.Any())
            {
                var adminUser = new Usuario
                {
                    Nombre = "Admin Principal",
                    Email = "admin@dominio.com",
                    // ¡IMPORTANTE! Esta contraseña es solo para desarrollo.
                    // En un sistema real, NUNCA guardes contraseñas en texto plano.
                    PasswordHash = "admin123",
                    Activo = true,
                    RolId = adminRol.Id
                };
                context.Usuarios.Add(adminUser);
                context.SaveChanges();
            }

        }


    }
}