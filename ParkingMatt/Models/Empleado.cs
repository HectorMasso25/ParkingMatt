using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingMatt.Models
{
    [Table("empleado")]
    public class Empleado
    {

        [Column("cc")]
        [Display(Name ="Cédula")]
        [Required]
        [Key]
        public int Cc { get; set; }

        [Column("nombre")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }
    }
}
