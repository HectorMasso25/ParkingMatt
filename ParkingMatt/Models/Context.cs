using Microsoft.EntityFrameworkCore;
using ParkingMatt.Models;

namespace ParkingMatt.Models
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options)
            : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);
        }
        public DbSet<Empleado> Empleados { get; set; }

        public DbSet<TipoVehiculo> TipoVehiculo { get; set; }

        public DbSet<Celda> Celda { get; set; }

        public DbSet<Vehiculo> Vehiculos { get; set; }


        public DbSet<Registro> Registro { get; set; }
    }
}
