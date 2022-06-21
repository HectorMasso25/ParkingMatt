using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingMatt.Models
{
    [Table("celda")]
    public class Celda
    {
        [Column("id")]
        [Display(Name = "Número de Celda")]
        [Required]
        [Key]
        public int Id { get; set; }

        [Column("estado")]
        [Display(Name = "Estado de la Celda")]
        [Required]
        public string Estado { get; set; }
    }
}
