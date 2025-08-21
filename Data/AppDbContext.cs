using Microsoft.EntityFrameworkCore;
using TransportesMeyerlizAppWeb.Models;

namespace TransportesMeyerlizAppWeb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<TipoDocumento> TiposDocumento { get; set; }
        public DbSet<Marca> Marcas { get; set; }
        public DbSet<Modelo> Modelos { get; set; }
        public DbSet<EstadoVehiculo> EstadosVehiculo { get; set; }
        public DbSet<Vehiculo> Vehiculos { get; set; }
        public DbSet<ContratoAlquiler> Contratos { get; set; }
        public DbSet<EstadoContrato> EstadosContrato { get; set; }
        public DbSet<MetodoPago> MetodosPago { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<TipoMantenimiento> TiposMantenimiento { get; set; }
        public DbSet<Mantenimiento> Mantenimientos { get; set; }
        public DbSet<RolSistema> RolesSistema { get; set; }
        public DbSet<UsuarioSistema> UsuariosSistema { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Tablas explícitas
            modelBuilder.Entity<Cliente>().ToTable("Cliente");
            modelBuilder.Entity<TipoDocumento>().ToTable("TipoDocumento");
            modelBuilder.Entity<Marca>().ToTable("Marca");
            modelBuilder.Entity<Modelo>().ToTable("Modelo");
            modelBuilder.Entity<EstadoVehiculo>().ToTable("EstadoVehiculo");
            modelBuilder.Entity<Vehiculo>().ToTable("Vehiculo");
            modelBuilder.Entity<ContratoAlquiler>().ToTable("ContratoAlquiler");
            modelBuilder.Entity<EstadoContrato>().ToTable("EstadoContrato");
            modelBuilder.Entity<MetodoPago>().ToTable("MetodoPago");
            modelBuilder.Entity<Pago>().ToTable("Pago");
            modelBuilder.Entity<TipoMantenimiento>().ToTable("TipoMantenimiento");
            modelBuilder.Entity<Mantenimiento>().ToTable("Mantenimiento");
            modelBuilder.Entity<RolSistema>().ToTable("RolSistema");
            modelBuilder.Entity<UsuarioSistema>().ToTable("UsuarioSistema");

            // RESTRICCIONES ADICIONALES

            // Vehículo - Placa única
            modelBuilder.Entity<Vehiculo>()
                .HasIndex(v => v.Placa)
                .IsUnique();

            // Cliente - NumeroDocumento único
            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.NumeroDocumento)
                .IsUnique();

            // TipoDocumento - Codigo único
            modelBuilder.Entity<TipoDocumento>()
                .HasIndex(td => td.Codigo)
                .IsUnique();

            // ContratoAlquiler - relación con contrato anterior
            modelBuilder.Entity<ContratoAlquiler>()
                .HasOne(c => c.ContratoAnterior)
                .WithMany(c => c.ContratosRenovados)
                .HasForeignKey(c => c.IdContratoAnterior)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }   
}
