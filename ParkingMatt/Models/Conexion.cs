using Microsoft.EntityFrameworkCore;

namespace ParkingMatt.Models
{
    public class Conexion : DbContext
    {
        public Conexion(DbContextOptions<Conexion> options)
            : base(options)
        {
        }
        public DbSet<Empleado> Empleados { get; set; }
    }
}
