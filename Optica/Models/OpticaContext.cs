using Microsoft.EntityFrameworkCore;

namespace Optica.Models
{
    public class OpticaContext : DbContext
    {
        public OpticaContext(DbContextOptions<OpticaContext> options)
            : base(options)
        {
        }

        // ==== DbSets existentes ====
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Compra> Compras { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<Persona> Personas { get; set; }
        public DbSet<ProductoVenta> ProductosVenta { get; set; }

        // ==== DbSets agregados ====
        public DbSet<HistoriaClinica> HistoriaClinicas { get; set; }
        public DbSet<Diagnostico> Diagnosticos { get; set; }
        public DbSet<Cita> Citas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== Proveedor =====
            modelBuilder.Entity<Proveedor>(entity =>
            {
                entity.ToTable("proveedor");

                entity.HasKey(e => e.IdProveedorNit);
                entity.Property(e => e.IdProveedorNit).HasColumnName("id_proveedor_nit");
                entity.Property(e => e.Nombre).HasColumnName("nombre");
                entity.Property(e => e.Telefono).HasColumnName("telefono");
                entity.Property(e => e.Correo).HasColumnName("correo");
                entity.Property(e => e.Direccion).HasColumnName("direccion");
                entity.Property(e => e.Activo).HasColumnName("activo");
            });

            // ===== Producto =====
            modelBuilder.Entity<Producto>(entity =>
            {
                entity.ToTable("producto");

                entity.HasKey(e => e.IdProducto);
                entity.Property(e => e.IdProducto).HasColumnName("id_producto");
                entity.Property(e => e.Nombre).HasColumnName("nombre");
                entity.Property(e => e.Precio).HasColumnName("precio");
                entity.Property(e => e.Stock).HasColumnName("stock");
                entity.Property(e => e.Activo).HasColumnName("activo");
                entity.Property(e => e.FechaActualizacion).HasColumnName("fecha_actualizacion");
            });

            // ===== Compra =====
            modelBuilder.Entity<Compra>(entity =>
            {
                entity.ToTable("compra");

                entity.HasKey(e => e.IdCompra);
                entity.Property(e => e.IdCompra).HasColumnName("id_compra");
                entity.Property(e => e.FechaCompra).HasColumnName("fecha_compra").HasColumnType("date");
                entity.Property(e => e.IdProveedor).HasColumnName("id_proveedor");
                entity.Property(e => e.IdProducto).HasColumnName("id_producto");
                entity.Property(e => e.Cantidad).HasColumnName("cantidad");
                entity.Property(e => e.PrecioUnitario).HasColumnName("precio_unitario");
                entity.Property(e => e.Total).HasColumnName("total");
                entity.Property(e => e.MetodoPago).HasColumnName("metodo_pago");
                entity.Property(e => e.Estado).HasColumnName("estado");
                entity.Property(e => e.Observaciones).HasColumnName("observaciones");

                entity.HasOne(d => d.Proveedor)
                      .WithMany(p => p.Compras)
                      .HasForeignKey(d => d.IdProveedor);

                entity.HasOne(d => d.Producto)
                      .WithMany(p => p.Compras)
                      .HasForeignKey(d => d.IdProducto);
            });

            // ===== Venta =====
            modelBuilder.Entity<Venta>(entity =>
            {
                entity.ToTable("venta");
                entity.HasKey(e => e.IdVenta);

                entity.Property(e => e.IdVenta).HasColumnName("id_venta");
                entity.Property(e => e.Fecha).HasColumnName("fecha").HasColumnType("date");
                entity.Property(e => e.Total).HasColumnName("total");
                entity.Property(e => e.Abono).HasColumnName("abono");
                entity.Property(e => e.FechaEntrega).HasColumnName("fecha_entrega").HasColumnType("date");

                // 👇 ahora son long en el modelo, compatibles con Persona.IdPersona (long)
                entity.Property(e => e.IdUsuarioPaciente).HasColumnName("id_usuariopaciente");
                entity.Property(e => e.IdUsuarioEmpleado).HasColumnName("id_usuarioempleado");

                entity.HasOne(v => v.UsuarioPaciente)
                      .WithMany()
                      .HasForeignKey(v => v.IdUsuarioPaciente)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(v => v.UsuarioEmpleado)
                      .WithMany()
                      .HasForeignKey(v => v.IdUsuarioEmpleado)
                      .OnDelete(DeleteBehavior.Restrict);
            });


            // ===== ProductoVenta =====
            modelBuilder.Entity<ProductoVenta>(entity =>
            {
                entity.ToTable("producto_venta");
                entity.HasKey(e => e.IdProductoVenta);

                entity.Property(e => e.IdProductoVenta).HasColumnName("id_productoventa");
                entity.Property(e => e.IdVenta).HasColumnName("id_venta");
                entity.Property(e => e.IdProducto).HasColumnName("id_producto");
                entity.Property(e => e.Cantidad).HasColumnName("cantidad");

                entity.HasOne(e => e.Venta)
                      .WithMany()
                      .HasForeignKey(e => e.IdVenta)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Producto)
                      .WithMany()
                      .HasForeignKey(e => e.IdProducto)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== HistoriaClinica =====
            modelBuilder.Entity<HistoriaClinica>(entity =>
            {
                entity.ToTable("historiaclinica");
                entity.HasKey(e => e.IdHistoriaClinica);

                entity.Property(e => e.IdHistoriaClinica).HasColumnName("id_historiaclinica");
                entity.Property(e => e.FechaCreacion).HasColumnName("fecha_creacion").HasColumnType("date");
                entity.Property(e => e.Activo).HasColumnName("activo");
            });

            // ===== Diagnostico =====
            modelBuilder.Entity<Diagnostico>(entity =>
            {
                entity.ToTable("diagnostico");
                entity.HasKey(e => e.IdDiagnostico);

                entity.Property(e => e.IdDiagnostico).HasColumnName("id_diagnostico");
                entity.Property(e => e.FechaEdicion).HasColumnName("fecha_edicion").HasColumnType("date");
                entity.Property(e => e.Descripcion).HasColumnName("descripcion");
                entity.Property(e => e.Observaciones).HasColumnName("observaciones");
                entity.Property(e => e.IdHistoriaClinica).HasColumnName("id_historiaclinica");

                entity.HasOne(d => d.HistoriaClinica)
                      .WithMany()
                      .HasForeignKey(d => d.IdHistoriaClinica);
            });

            // ===== Cita =====
            modelBuilder.Entity<Cita>(entity =>
            {
                entity.ToTable("cita");
                entity.HasKey(e => e.IdCita);

                entity.Property(e => e.IdCita).HasColumnName("id_cita");
                entity.Property(e => e.Fecha).HasColumnName("fecha").HasColumnType("date");
                entity.Property(e => e.Hora).HasColumnName("hora").HasColumnType("time");
                entity.Property(e => e.Motivo).HasColumnName("motivo");
                entity.Property(e => e.Estado).HasColumnName("estado");

                entity.Property(e => e.IdUsuarioPaciente).HasColumnName("id_usuariopaciente");
                entity.Property(e => e.IdUsuarioEmpleado).HasColumnName("id_usuarioempleado");
                entity.Property(e => e.IdHistoriaClinica).HasColumnName("id_historiaclinica");

                entity.HasOne(c => c.HistoriaClinica)
                      .WithMany()
                      .HasForeignKey(c => c.IdHistoriaClinica);

                entity.HasOne(c => c.UsuarioPaciente)
                      .WithMany()
                      .HasForeignKey(c => c.IdUsuarioPaciente);

                entity.HasOne(c => c.UsuarioEmpleado)
                      .WithMany()
                      .HasForeignKey(c => c.IdUsuarioEmpleado);
            });

        }
    }
}
