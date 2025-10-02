using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace optica.Models
{
    public class OpticaContext : IdentityDbContext<IdentityUser, IdentityRole, string>
    {
        public OpticaContext(DbContextOptions<OpticaContext> options) : base(options) { }

        // ============================
        // Tablas de tu dominio
        // ============================
        public DbSet<Persona> Persona { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Perfil> Perfil { get; set; }
        public DbSet<UsuarioPerfil> UsuarioPerfil { get; set; }
        public DbSet<HistoriaClinica> HistoriaClinica { get; set; }
        public DbSet<Cita> Cita { get; set; }
        public DbSet<Diagnostico> Diagnostico { get; set; }
        public DbSet<Tratamiento> Tratamiento { get; set; }
        public DbSet<Venta> Venta { get; set; }
        public DbSet<MedioDePago> MedioDePago { get; set; }
        public DbSet<Ventapago> Ventapago { get; set; }
        public DbSet<ProductoVenta> ProductoVenta { get; set; }
        public DbSet<Compra> Compra { get; set; }
        public DbSet<ProductoCompra> ProductoCompra { get; set; }
        public DbSet<Proveedor> Proveedor { get; set; }
        public DbSet<ProveedorCompra> ProveedorCompra { get; set; }
        public DbSet<Producto> Producto { get; set; }  // ✅ agregado

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Tablas Identity en minúsculas
            modelBuilder.Entity<IdentityUser>(b => { b.ToTable("aspnetusers"); });
            modelBuilder.Entity<IdentityRole>(b => { b.ToTable("aspnetroles"); });
            modelBuilder.Entity<IdentityUserRole<string>>(b => { b.ToTable("aspnetuserroles"); });
            modelBuilder.Entity<IdentityUserClaim<string>>(b => { b.ToTable("aspnetuserclaims"); });
            modelBuilder.Entity<IdentityRoleClaim<string>>(b => { b.ToTable("aspnetroleclaims"); });
            modelBuilder.Entity<IdentityUserLogin<string>>(b => { b.ToTable("aspnetuserlogins"); });
            modelBuilder.Entity<IdentityUserToken<string>>(b => { b.ToTable("aspnetusertokens"); });

            // -------- Persona --------
            modelBuilder.Entity<Persona>(entity =>
            {
                entity.ToTable("persona");
                entity.HasKey(p => p.IdPersona);

                entity.Property(p => p.IdPersona).HasColumnName("id_persona");
                entity.Property(p => p.TipoDocumento).HasColumnName("tipo_documento");
                entity.Property(p => p.Documento).HasColumnName("documento");
                entity.Property(p => p.PrimerNombre).HasColumnName("primer_nombre");
                entity.Property(p => p.SegundoNombre).HasColumnName("segundo_nombre");
                entity.Property(p => p.PrimerApellido).HasColumnName("primer_apellido");
                entity.Property(p => p.SegundoApellido).HasColumnName("segundo_apellido");
                entity.Property(p => p.Correo).HasColumnName("correo");
                entity.Property(p => p.Telefono).HasColumnName("telefono");
                entity.Property(p => p.Direccion).HasColumnName("direccion");
                entity.Property(p => p.FechaNacimiento).HasColumnName("fecha_nacimiento");
                entity.Property(p => p.Activo).HasColumnName("activo");
                entity.Property(p => p.Rol).HasColumnName("rol");
            });

            // -------- Usuario --------
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("usuario");
                entity.HasKey(u => u.IdUsuario);

                entity.Property(u => u.IdUsuario).HasColumnName("id_usuario");
                entity.Property(u => u.NombreUsuario).HasColumnName("nombre_usuario");
                entity.Property(u => u.Clave).HasColumnName("clave");
                entity.Property(u => u.IdPersona).HasColumnName("id_persona");

                entity.HasOne(u => u.Persona)
                      .WithMany()
                      .HasForeignKey(u => u.IdPersona)
                      .HasConstraintName("fk_u_idpersona")
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // -------- Perfil --------
            modelBuilder.Entity<Perfil>(entity =>
            {
                entity.ToTable("perfil");
                entity.HasKey(p => p.IdPerfil);

                entity.Property(p => p.IdPerfil).HasColumnName("id_perfil");
                entity.Property(p => p.Nombre).HasColumnName("nombre");
            });

            // -------- UsuarioPerfil --------
            modelBuilder.Entity<UsuarioPerfil>(entity =>
            {
                entity.ToTable("usuario_perfil");
                entity.HasKey(up => up.IdUsuarioPerfil);

                entity.Property(up => up.IdUsuarioPerfil).HasColumnName("id_usuarioperfil");
                entity.Property(up => up.IdUsuario).HasColumnName("id_usuario");
                entity.Property(up => up.IdPerfil).HasColumnName("id_perfil");

                entity.HasOne(up => up.Usuario)
                      .WithMany(u => u.UsuarioPerfiles)
                      .HasForeignKey(up => up.IdUsuario)
                      .HasConstraintName("fk_up_idusuario")
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(up => up.Perfil)
                      .WithMany(p => p.UsuarioPerfiles)
                      .HasForeignKey(up => up.IdPerfil)
                      .HasConstraintName("fk_up_idperfil")
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // -------- Producto --------
            modelBuilder.Entity<Producto>(entity =>
            {
                entity.ToTable("producto");
                entity.HasKey(p => p.IdProducto);

                entity.Property(p => p.IdProducto).HasColumnName("id_producto");
                entity.Property(p => p.Nombre).HasColumnName("nombre");
                entity.Property(p => p.Descripcion).HasColumnName("descripcion");
                entity.Property(p => p.Precio).HasColumnName("precio");
                entity.Property(p => p.Stock).HasColumnName("stock");
                entity.Property(p => p.Activo).HasColumnName("activo");
            });

            // -------- Otras tablas --------
            modelBuilder.Entity<HistoriaClinica>().ToTable("historiaclinica");
            modelBuilder.Entity<Cita>().ToTable("cita");
            modelBuilder.Entity<Diagnostico>().ToTable("diagnostico");
            modelBuilder.Entity<Tratamiento>().ToTable("tratamiento");
            modelBuilder.Entity<Venta>().ToTable("venta");
            modelBuilder.Entity<MedioDePago>().ToTable("medio_de_pago");
            modelBuilder.Entity<Ventapago>().ToTable("venta_pago");
            modelBuilder.Entity<ProductoVenta>().ToTable("producto_venta");
            modelBuilder.Entity<Compra>().ToTable("compra");
            modelBuilder.Entity<ProductoCompra>().ToTable("producto_compra");
            modelBuilder.Entity<Proveedor>().ToTable("proveedor");
            modelBuilder.Entity<ProveedorCompra>().ToTable("proveedor_compra");
        }
    }
}
