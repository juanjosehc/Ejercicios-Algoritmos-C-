using Microsoft.EntityFrameworkCore;
using Distribuidora.WebApp.Models; // Asegúrate que el namespace sea el correcto

namespace Distribuidora.WebApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Permiso> Permisos { get; set; }
        public DbSet<RolPermiso> RolPermisos { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<PedidoProducto> PedidoProductos { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<VentaProducto> VentaProductos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configurar llaves primarias compuestas para tablas intermedias
            modelBuilder.Entity<RolPermiso>().HasKey(rp => new { rp.RolId, rp.PermisoId });
            modelBuilder.Entity<PedidoProducto>().HasKey(pp => new { pp.PedidoId, pp.ProductoId });
            modelBuilder.Entity<VentaProducto>().HasKey(vp => new { vp.VentaId, vp.ProductoId });

            // Especificar la precisión para los campos decimales y evitar advertencias
            modelBuilder.Entity<Producto>()
                .Property(p => p.PrecioVenta)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<VentaProducto>()
                .Property(vp => vp.PrecioUnitario)
                .HasColumnType("decimal(18, 2)");

            // --- INICIO DE LA CORRECCIÓN ---
            modelBuilder.Entity<PedidoProducto>()
                .Property(pp => pp.PrecioUnitario)
                .HasColumnType("decimal(18, 2)");
            // --- FIN DE LA CORRECCIÓN ---
        }
    }
}
