using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingMatt.Models
{
    [Table("tipo_vehiculo")]
    public class TipoVehiculo
    {
        [Column("id")]
        [Key]
        public int Id { get; set; }

        [Column("nombre")]
        [Display(Name = "Nombre Vehículo")]
        public string Nombre { get; set; }
    }
}
