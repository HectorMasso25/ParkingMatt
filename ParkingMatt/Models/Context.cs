using Microsoft.EntityFrameworkCore;

namespace ParkingMatt.Models
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options)
            : base(options)
        {
        }
        public DbSet<Empleado> Empleados { get; set; }

        public DbSet<TipoVehiculo> TipoVehiculo { get; set; }

        public DbSet<Celda> Celda { get; set; }

        public DbSet<Vehiculo> Vehiculos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        { 
        }
    }
}
